using LPS.Core.Interfaces;

namespace LPS.Core.Telemetry
{
    /// <summary>
    /// Default no-op ITelemetryContextProvider. Consumers should provide their own
    /// implementation (e.g. reading from IHttpContextAccessor) via dependency injection.
    /// </summary>
    public class NullTelemetryContextProvider : ITelemetryContextProvider
    {
        public string GetSessionId() => string.Empty;
        public string GetUserId() => string.Empty;
    }
}
