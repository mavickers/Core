using LPS.Core.Interfaces;
using Microsoft.ApplicationInsights.DataContracts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LPS.Core.Telemetry
{
    /// <summary>
    /// Telemetry Tracker members specifically concerned with tracking execution
    /// </summary>
    public partial class AppInsightsTelemetryWorker : ITelemetryWorker
    {
        private TrackedDependency _dependency;
        private Exception _exception;
        private string _message;
        private bool _condition = true;
        private readonly Stack<string> _prefixes = new();

        private string _prefix => _prefixes.Count > 1 ? $"[{string.Join(" => ", _prefixes.Reverse())}]" : _prefixes.Any() ? _prefixes.First() : string.Empty;

        public ITelemetryWorker If(bool condition)
        {
            _condition = condition;

            return this;
        }

        public ITelemetryWorker SetDependency(TrackedDependency dependency)
        {
            _dependency = dependency;

            return this;
        }

        public ITelemetryWorker SetException(Exception exception)
        {
            _exception = exception;

            return this;
        }

        public ITelemetryWorker SetPrefix(string prefix)
        {
            _prefixes.Clear();

            if (!string.IsNullOrWhiteSpace(prefix)) _prefixes.Push(prefix);

            return this;
        }

        public ITelemetryWorker SetPrefixes(params string[] prefixes)
        {
            _prefixes.Clear();

            if (prefixes == null || prefixes.Length == 0) return this;

            foreach (var prefix in prefixes)
            {
                _prefixes.Push(string.IsNullOrWhiteSpace(prefix) ? "(N/A)" : prefix);
            }

            return this;
        }

        public ITelemetryWorker ClearException()
        {
            _exception = null;

            return this;
        }

        /// <summary>
        /// Clears data, exception, and messages from the telemetry client.
        /// </summary>
        /// <returns></returns>
        public ITelemetryWorker Clear(bool withClearPrefix = false)
        {
            _condition = true;

            ClearData();
            ClearException();
            ClearMessage();

            if (withClearPrefix) ClearPrefix();

            return this;
        }

        public ITelemetryWorker ClearMessage()
        {
            _message = null;

            return this;
        }

        public ITelemetryWorker ClearPrefix()
        {
            _prefixes.Clear();

            return this;
        }

        public ITelemetryWorker PopPrefix()
        {
            _prefixes.Pop();

            return this;
        }

        public ITelemetryWorker PushPrefix(string prefix)
        {
            if (!string.IsNullOrWhiteSpace(prefix)) _prefixes.Push(prefix);

            return this;
        }

        public ITelemetryWorker SetMessage(string message)
        {
            _message = $"[{ShortTrackerid}] {_prefix} {message}";

            return this;
        }

        public ITelemetryWorker SendDependency()
        {
            if (!IsTrackingDependencies) return this;
            if (_condition) AppInsightsTelemetryWorker.Client.TrackDependency(_dependency?.Type ?? "N/A", _dependency?.Name ?? "N/A", _dependency?.Data ?? "N/A", _dependency?.Target ?? "N/A", _timeStamp, _stopwatch.Elapsed, _dependency?.Result ?? "N/A", _dependency?.Success ?? false);

            Clear();

            return this;
        }

        public ITelemetryWorker SendEvent(string eventMessage)
        {
            if (!IsTrackingEvents) return this;
            if (_condition) AppInsightsTelemetryWorker.Client.TrackEvent(eventMessage);

            Clear();

            return this;
        }

        public ITelemetryWorker SendEvent(EventTelemetry eventTelemetry)
        {
            if (!IsTrackingEvents) return this;
            if (_condition) AppInsightsTelemetryWorker.Client.TrackEvent(eventTelemetry);

            Clear();

            return this;
        }

        public ITelemetryWorker SendException()
        {
            if (!IsTrackingExceptions) return this;

            var exception = _exception ?? new Exception("No Exception Data Given");
            var exceptionTelemetry = new ExceptionTelemetry { Message = $"{_message}", Exception = exception };

            if (TrackingProps?.Count > 0)
            {
                foreach (KeyValuePair<string, string> item in TrackingProps)
                {
                    if (!string.IsNullOrWhiteSpace(item.Key) && !exceptionTelemetry.Properties.ContainsKey(item.Key))
                    {
                        exceptionTelemetry.Properties[item.Key] = item.Value;
                    }
                }
            }

            _data["exception-message"] = exception.Message;
            exceptionTelemetry.Properties["exception-message"] = exception.Message;

            // always track exceptions - bypass condition check

            Client.TrackException(exceptionTelemetry);
            Client.Flush();

            Clear();

            return this;
        }

        public ITelemetryWorker SendException(string message)
        {
            _message = $"[{ShortTrackerid}] {_prefix} {message}";

            return SendException();
        }

        public ITelemetryWorker SendException(Exception exception)
        {
            return SetException(exception).SendException();
        }

        public ITelemetryWorker SendException(string message, Exception exception)
        {
            return SetMessage(message).SetException(exception).SendException();
        }

        public ITelemetryWorker SendResult(Result result) => SendResult(null, result);
        /// <summary>
        /// Use this to send pre-formatted telemetry using a Result
        /// </summary>
        /// <param name="message"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        /// <remarks>
        /// Complete message will be formatted as
        /// "{message} - {result.Text} ({result.Code}) - {result.ResultError.Message}"
        /// </remarks>
        public ITelemetryWorker SendResult(string message, Result result)
        {
            var normalizedMessage = string.IsNullOrWhiteSpace(message) ? "Result: " : $"{message}: ";
            var newMessage = $"{normalizedMessage}{result.ResultText} - ({result.Error.Code})";

            foreach (var msg in result.Error.Messages)
            {
                if (!string.IsNullOrWhiteSpace(msg)) newMessage = $"{newMessage} - {msg}";
            }

            SetMessage(newMessage);

            foreach (var data in result.Data)
            {
                SetData(data.Key, data.Value);
            }

            SetException(result.Error.Exception);

            return result.IsFailure ? SendException(result.Error.Exception) : SendTrace();
        }

        public ITelemetryWorker SendTrace(string message)
        {
            _message = $"[{ShortTrackerid}] {_prefix} {message}";

            return SendTrace();
        }

        public ITelemetryWorker SendTrace(List<string> messages)
        {
            messages?.ForEach(message => SendTrace(message));

            return this;
        }

        public ITelemetryWorker SendTrace()
        {
            if (IsTrackingTraces && _condition) Client.TrackTrace(_message ?? "N/A", (IDictionary<string, string>)TrackingProps);

            Clear();

            return this;
        }

        public ITelemetryWorker SetTrackerId(Guid id)
        {
            _trackerId = id;
            _properties["TrackerId"] = _trackerId.ToString();

            return this;
        }
    }
}
