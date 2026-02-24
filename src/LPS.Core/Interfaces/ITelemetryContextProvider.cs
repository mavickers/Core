namespace LPS.Core.Interfaces
{
    /// <summary>
    /// Provides context information for telemetry tracking (e.g., session ID, user ID).
    /// </summary>
    public interface ITelemetryContextProvider
    {
        string GetSessionId();
        string GetUserId();
    }
}
