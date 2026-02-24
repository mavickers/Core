using LPS.Core.Constants;
using LPS.Core.Extensions;
using LPS.Core.Interfaces;
using LPS.Core.Services;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using static LPS.Core.Constants.EnvironmentalKeys;

namespace LPS.Core.Telemetry
{
    /// <summary>
    /// Telemetry Tracking members specifically concerned with internal tracking logic
    /// </summary>
    public partial class AppInsightsTelemetryWorker
    {
        private static TelemetryClient _client;
        private static readonly object _clientLock = new();

        internal static void Configure(IConfiguration configuration)
        {
            lock (_clientLock)
            {
                var connectionString = configuration?[ConfigKeys.AppInsightsConnectionString];
                var config = string.IsNullOrWhiteSpace(connectionString)
                    ? new TelemetryConfiguration()
                    : new TelemetryConfiguration { ConnectionString = connectionString };
                _client = new TelemetryClient(config);
            }
        }

        private static TelemetryClient Client
        {
            get
            {
                if (_client != null) return _client;
                lock (_clientLock)
                {
                    _client ??= new TelemetryClient(new TelemetryConfiguration());
                }
                return _client;
            }
        }

        private static TelemetryToTrackCacheStub _telemetryTrackingConfig;
        private static readonly List<string> defaultTelemetryToTrack = new() { "all" };
        private readonly Dictionary<string, object> _properties;
        private readonly Stopwatch _stopwatch;
        private readonly DateTime _timeStamp;
        private readonly RequestTelemetry _requestTelemetry;
        private Guid _trackerId = Guid.NewGuid();

        private static List<string> TelemetryTracking => _telemetryTrackingConfig?.Types ?? defaultTelemetryToTrack;

        protected readonly Dictionary<string, object> _data;

        public AppInsightsTelemetryWorker(string prefix = null, IDependencyResolver resolver = null, ITelemetryContextProvider contextProvider = null)
        {
            var provider = contextProvider ?? new NullTelemetryContextProvider();

            _requestTelemetry = new RequestTelemetry();
            _data = new Dictionary<string, object>();
            _properties = new Dictionary<string, object>();

            if (!string.IsNullOrEmpty(prefix)) _prefixes.Push(prefix);

            _telemetryTrackingConfig ??= resolver?.TryResolve<TelemetryToTrackCacheStub>(out var stub) == true ? stub : null;

            lock (_properties)
            {
                _properties.Add("TrackerId", TrackerId.ToString());
                _properties.Add("SessionId", provider.GetSessionId());
                _properties.Add("WebId", provider.GetUserId());
            }

            _stopwatch = Stopwatch.StartNew();
            _timeStamp = DateTime.UtcNow;
        }

        /// <summary>
        /// Build the props dictionary that is sent to the tracker.
        /// </summary>
        protected Dictionary<string, string> TrackingProps
        {
            get
            {
                var callerData = AssemblyExtensions.GetCallerData();

                this
                    .CallerAssembly(callerData.AssemblyName)
                    .CallerMemberName(callerData.MemberName)
                    .CallerFilePath(callerData.FilePath)
                    .CallerLineNumber(callerData.LineNumber)
                    .SetProperty("Application", "LPS.Core")
                    .SetProperty("Application Version", Runtime.AssemblyVersion)
                    .SetProperty("Azure Site", $"{Environment.GetEnvironmentVariable(WebsiteSiteName) ?? "N/A"}")
                    .SetProperty("Azure Region", $"{Environment.GetEnvironmentVariable(RegionName) ?? "N/A"}")
                    .SetProperty("Elapsed", _stopwatch.Elapsed.ToString())
                    .SetProperty("MessageId", Guid.NewGuid().ToString())
                    .SetProperty("Timestamp", _timeStamp.ToString(CultureInfo.InvariantCulture))
                    .SetProperty("Message", _message);

                return
                    _properties
                    .Concat(_data.ToDictionary(kvp => kvp.Key.ToTelemetryDataPropertyName(), kvp => kvp.Value))
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value?.ToString() ?? "NULL");
            }
        }

        public static AppInsightsTelemetryWorker New(string prefix = null, IDependencyResolver dependencyResolver = null) => new(prefix, dependencyResolver);

        private AppInsightsTelemetryWorker AddProperty(string key, object value, object defaultValue = default)
        {
            if ((value == null || string.IsNullOrWhiteSpace(value.ToString())) && defaultValue == default) return this;

            lock (_properties)
            {
                _properties.Add(key, value ?? defaultValue);
            }

            return this;
        }

        private AppInsightsTelemetryWorker RemoveProperty(string key)
        {
            lock (_properties)
            {
                _properties.Remove(key);
            }

            return this;
        }

        private AppInsightsTelemetryWorker SetProperty(string key, object value, object defaultValue = default)
        {
            return RemoveProperty(key).AddProperty(key, value, defaultValue);
        }

        protected Dictionary<string, object> Properties => _properties;

        public bool IsTrackingAll => TelemetryTracking != null && TelemetryTracking.Contains("all");
        public bool IsTrackingDependencies => TelemetryTracking != null && TelemetryTracking.ContainsAny("all", "dependency");
        public bool IsTrackingEvents => TelemetryTracking != null && TelemetryTracking.ContainsAny("all", "event");
        public bool IsTrackingExceptions => TelemetryTracking != null && TelemetryTracking.ContainsAny("all", "exception");
        public bool IsTrackingPerformaceCounters => TelemetryTracking != null && TelemetryTracking.ContainsAny("all", "performance-counter");
        public bool IsTrackingTraces => TelemetryTracking != null && TelemetryTracking.ContainsAny("all", "trace");

        public string CallerAssembly() => _properties.ContainsKey("CallerAssembly") ? _properties["CallerAssembly"].ToString() : null;
        protected AppInsightsTelemetryWorker CallerAssembly(string callerAssembly) => SetProperty("CallerAssembly", callerAssembly);
        public string CallerMemberName() => _properties.ContainsKey("CallerMemberName") ? _properties["CallerMemberName"].ToString() : null;
        protected AppInsightsTelemetryWorker CallerMemberName(string callerMemberName) => SetProperty("CallerMemberName", callerMemberName);
        public string CallerFilePath() => _properties.ContainsKey("CallerFilePath") ? _properties["CallerFilePath"].ToString() : null;
        protected AppInsightsTelemetryWorker CallerFilePath(string callerFilePath) => SetProperty("CallerFilePath", callerFilePath);
        public int CallerLineNumber() => _properties.ContainsKey("CallerLineNumber") ? _properties["CallerLineNumber"].ToString().TryParseIntOrDefault(0) : 0;
        protected AppInsightsTelemetryWorker CallerLineNumber(int callerLineNumber) => SetProperty("CallerLineNumber", callerLineNumber);

        public string OperationId => _requestTelemetry.Context.Operation.Id;
        public string ShortTrackerid => _trackerId.ToString().Split('-').Last();
        public Guid TrackerId => _trackerId;
        public string SessionId() => _properties.ContainsKey("SessionId") ? _properties["SessionId"].ToString() : null;
        public string WebId() => _properties.ContainsKey("WebId") ? _properties["WebId"].ToString() : null;

        /// <summary>
        /// Add misc data to the tracking properties.
        /// </summary>
        /// <returns></returns>
        public ITelemetryWorker AddData(string key, object value)
        {
            if (string.IsNullOrWhiteSpace(key)) return this;

            lock (_data) _data.Add(key, value);

            return this;
        }

        public ITelemetryWorker ClearData()
        {
            _data.Clear();

            return this;
        }

        public ITelemetryWorker RelateTelemetry(ITelemetryWorker telemetry) => telemetry == null ? this : SetTrackerId(telemetry.TrackerId);

        public AppInsightsTelemetryWorker RemoveData(string key)
        {
            lock (_data) _data.Remove(key);

            return this;
        }

        public ITelemetryWorker SetData(string key, object value)
        {
            return RemoveData(key).AddData(key, value);
        }

        public ITelemetryWorker SetData(IDictionary<string, string> data, string keyPrepend)
        {
            if (data == null) return this;

            foreach (var item in data)
            {
                SetData($"{keyPrepend} - {item.Key}", item.Value);
            }

            return this;
        }

        public Dictionary<string, object> Data() => _data;
        public object Data(string key) => !string.IsNullOrWhiteSpace(key) && _data.ContainsKey(key) ? _data[key] : null;

        public ITelemetryWorker RestartTimer()
        {
            _stopwatch.Restart();

            return this;
        }

        public T ReturnValue<T>(T value) => value;
    }
}
