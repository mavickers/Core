using LPS.Core.Extensions;
using LPS.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace LPS.Core.Telemetry
{
    public class TelemetryToTrackCacheStub
    {
        private static readonly object RefreshLock = new();

        public List<string> Types { get; }
        public bool WithAllTracking { get; private set; }
        public bool WithDependencyTracking { get; private set; }
        public bool WithEventTracking { get; private set; }
        public bool WithExceptionTracking { get; private set; }
        public bool WithPerformanceCounterTracking { get; private set; }
        public bool WithTraceTracking { get; private set; }

        public TelemetryToTrackCacheStub(ITelemetryTrackingConfig config)
        {
            Types = new List<string>();

            Refresh(config);
        }

        public TelemetryToTrackCacheStub Refresh(ITelemetryTrackingConfig config)
        {
            lock (RefreshLock)
            {
                var trackingTypes = config?.TelemetryTrackingTypes ?? new List<string> { "all" };

                Types.ClearWith(trackingTypes);
                WithAllTracking = trackingTypes.Any(el => el == "all");
                WithDependencyTracking = WithAllTracking || trackingTypes.Any(el => el == "dependency");
                WithEventTracking = WithAllTracking || trackingTypes.Any(el => el == "event");
                WithExceptionTracking = WithAllTracking || trackingTypes.Any(el => el == "exception");
                WithPerformanceCounterTracking = WithAllTracking || trackingTypes.Any(el => el == "performance-counters");
                WithTraceTracking = WithAllTracking || trackingTypes.Any(el => el == "trace");
            }

            return this;
        }
    }
}
