using LPS.Core.Interfaces;
using Microsoft.ApplicationInsights.DataContracts;
using System;
using System.Collections.Generic;

namespace LPS.Core.Telemetry
{
    /// <summary>
    /// Noop telemetry worker to facilitate conditional telemetry.
    /// </summary>
    /// <remarks>
    /// Conditionally inject this via ITelemetryWorker for noop telemetry calls.
    /// </remarks>
    public class NullTelemetryWorker : ITelemetryWorker
    {
        public string OperationId { get; } = Guid.Empty.ToString();
        public Guid TrackerId { get; } = Guid.NewGuid();

        public ITelemetryWorker AddData(string key, object value) => this;
        public ITelemetryWorker Clear(bool withClearPrefix = false) => this;
        public ITelemetryWorker ClearData() => this;
        public ITelemetryWorker ClearException() => this;
        public ITelemetryWorker ClearMessage() => this;

        public ITelemetryWorker ClearPrefix() => this;

        public ITelemetryWorker If(bool condition) => this;
        public ITelemetryWorker PopPrefix() => this;
        public ITelemetryWorker PushPrefix(string prefix) => this;
        public ITelemetryWorker RelateTelemetry(ITelemetryWorker telemetry) => this;
        public ITelemetryWorker RestartTimer() => this;

        public T ReturnValue<T>(T value) => value;

        public ITelemetryWorker SendDependency() => this;

        public ITelemetryWorker SendEvent(string eventMessage) => this;

        public ITelemetryWorker SendEvent(EventTelemetry eventTelemetry) => this;

        public ITelemetryWorker SendException() => this;

        public ITelemetryWorker SendException(string message) => this;

        public ITelemetryWorker SendException(Exception exception) => this;

        public ITelemetryWorker SendException(string message, Exception exception) => this;

        public ITelemetryWorker SendResult(Result result) => this;

        public ITelemetryWorker SendResult(string message, Result result) => this;

        public ITelemetryWorker SendTrace(string message) => this;

        public ITelemetryWorker SendTrace(List<string> messages) => this;

        public ITelemetryWorker SendTrace() => this;

        public ITelemetryWorker SetData(string key, object value) => this;
        public ITelemetryWorker SetData(IDictionary<string, string> data, string keyPrepend) => this;

        public ITelemetryWorker SetDependency(TrackedDependency dependency) => this;

        public ITelemetryWorker SetException(Exception exception) => this;

        public ITelemetryWorker SetMessage(string message) => this;
        public ITelemetryWorker SetPrefix(string prefix) => this;
        public ITelemetryWorker SetPrefixes(params string[] prefixes) => this;
        public ITelemetryWorker SetTrackerId(Guid trackerId) => this;
    }
}
