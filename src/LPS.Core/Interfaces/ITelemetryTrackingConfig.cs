using System.Collections.Generic;

namespace LPS.Core.Interfaces
{
    /// <summary>
    /// Provides the list of telemetry tracking types to enable.
    /// </summary>
    public interface ITelemetryTrackingConfig
    {
        List<string> TelemetryTrackingTypes { get; }
    }
}
