using LPS.Core.Telemetry;
using Microsoft.ApplicationInsights.DataContracts;
using System;
using System.Collections.Generic;

namespace LPS.Core.Interfaces
{
    public interface ITelemetryWorker
    {
        string OperationId { get; }
        Guid TrackerId { get; }

        ITelemetryWorker AddData(string key, object value);
        ITelemetryWorker If(bool condition);
        ITelemetryWorker ClearData();
        ITelemetryWorker ClearException();
        ITelemetryWorker Clear(bool withClearPrefix = false);
        ITelemetryWorker ClearMessage();
        ITelemetryWorker ClearPrefix();
        ITelemetryWorker PopPrefix();
        ITelemetryWorker PushPrefix(string prefix);
        /// <summary>
        /// Relates a telemetry worker to the current worker.
        /// </summary>
        /// <param name="telemetry"></param>
        /// <returns></returns>
        ITelemetryWorker RelateTelemetry(ITelemetryWorker telemetry);
        ITelemetryWorker RestartTimer();
        /// <summary>
        /// Facilitates fluent syntax for returning a value from a method after telemetry has been sent.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        T ReturnValue<T>(T value);
        ITelemetryWorker SendDependency();
        ITelemetryWorker SendEvent(string eventMessage);
        ITelemetryWorker SendEvent(EventTelemetry eventTelemetry);
        ITelemetryWorker SendException();
        ITelemetryWorker SendException(string message);
        ITelemetryWorker SendException(Exception exception);
        ITelemetryWorker SendException(string message, Exception exception);
        ITelemetryWorker SendResult(Result result);
        ITelemetryWorker SendResult(string message, Result result);
        ITelemetryWorker SendTrace(string message);
        ITelemetryWorker SendTrace(List<string> messages);
        ITelemetryWorker SendTrace();
        ITelemetryWorker SetData(string key, object value);
        ITelemetryWorker SetData(IDictionary<string, string> data, string keyPrepend = null);
        ITelemetryWorker SetDependency(TrackedDependency dependency);
        ITelemetryWorker SetException(Exception exception);
        ITelemetryWorker SetMessage(string message);
        ITelemetryWorker SetPrefix(string prefix);
        ITelemetryWorker SetPrefixes(params string[] prefixes);
        ITelemetryWorker SetTrackerId(Guid id);
    }
}
