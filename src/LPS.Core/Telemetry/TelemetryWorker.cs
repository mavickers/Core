using LPS.Core.Extensions;
using LPS.Core.Interfaces;
using LPS.Core.Options;
using Microsoft.Extensions.Configuration;
using System;
using static LPS.Core.Options.StandardTelemetryModes;

namespace LPS.Core.Telemetry
{
    /// <summary>
    /// Facade in front of telemetry workers, and extension methods
    /// </summary>
    public static class TelemetryWorker
    {
        private static IDependencyResolver _resolver;

        public static void Initialize(IDependencyResolver resolver, IConfiguration configuration = null)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));

            if (configuration != null)
            {
                AppInsightsTelemetryWorker.Configure(configuration);
            }

            _resolver.Bind(args => args?.GetFirst<IDependencyResolver>()?.Resolve<ILocator<ITelemetryWorker>>().Resolve(args), DependencyScopes.Transient);
            _resolver.Bind<ILocator<ITelemetryWorker>>(new TelemetryTrackingLocator(), DependencyScopes.Singleton);
        }

        public static ITelemetryWorker Get(object[] args) => Get(args, Array.Empty<string>());

        /// <summary>
        /// Returns the first telemetry worker found in the args, or returns a new one
        /// </summary>
        /// <param name="args">Object array that may contain an ITelemetryWorker</param>
        /// <param name="newPrefixes">Prefixes to add if a new worker is created</param>
        /// <returns></returns>
        public static ITelemetryWorker Get(object[] args, params string[] newPrefixes)
        {
            return args == null || !args.TryGetFirst<ITelemetryWorker>(out var telemetry) ? New(newPrefixes) : telemetry;
        }

        ///<remarks>
        ///Returns NullTelemetryWorker if mode is None.
        ///</remarks>
        public static ITelemetryWorker New(StandardTelemetryModes mode, params string[] prefixes) => New(mode is not None, null, prefixes);
        public static ITelemetryWorker New(params string[] prefixes) => New(true, null, prefixes);
        public static ITelemetryWorker New(bool condition, params string[] prefixes) => New(condition, null, prefixes);
        ///<remarks>
        ///Returns NullTelemetryWorker if mode is None.
        ///</remarks>
        public static ITelemetryWorker New(StandardTelemetryModes mode, ITelemetryWorker relatedTelemetry, params string[] prefixes) => New(mode is not None, relatedTelemetry, prefixes);
        public static ITelemetryWorker New(ITelemetryWorker relatedTelemetry, params string[] prefixes) => New(true, relatedTelemetry, prefixes);
        public static ITelemetryWorker New(Guid relatedTelemetryId, params string[] prefixes) => New(true, relatedTelemetryId, prefixes);
        public static ITelemetryWorker New(bool condition, ITelemetryWorker relatedTelemetry = null, params string[] prefixes) => Resolve(condition).RelateTelemetry(relatedTelemetry).SetPrefixes(prefixes);
        public static ITelemetryWorker New(bool condition, Guid relatedTelemetryId, params string[] prefixes) => Resolve(condition).SetTrackerId(relatedTelemetryId).SetPrefixes(prefixes);
        public static ITelemetryWorker Null() => new NullTelemetryWorker();

        private static ITelemetryWorker Resolve(bool condition)
        {
            if (_resolver == null) return new NullTelemetryWorker();

            return _resolver.Resolve<ITelemetryWorker>(condition);
        }
    }
}
