using LPS.Core.Extensions;
using LPS.Core.Interfaces;
using LPS.Core.Models;
using LPS.Core.Options;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LPS.Core.Telemetry
{
    public class TelemetryTrackingLocator : ILocator<ITelemetryWorker>
    {
        private readonly Func<bool> _killSwitchCheck;

        public TelemetryTrackingLocator(Func<bool> killSwitchCheck = null)
        {
            _killSwitchCheck = killSwitchCheck ?? (() => false);
        }

        public ITelemetryWorker CreateItem() => CreateItem(new object[] { });
        public ITelemetryWorker CreateItem(params object[] args) => Resolve(args);
        public ITelemetryWorker Resolve() => Resolve(new object[] { });
        public ITelemetryWorker Resolve(params object[] args)
        {
            if (_killSwitchCheck()) return new NullTelemetryWorker();

            var prefix = args.GetFirst<string>();
            var resolver = args.GetFirst<IDependencyResolver>();

            if (!args.TryGetFirst<FeatureFlagBooleanAssert>(out var assertOption)) assertOption = FeatureFlagBooleanAssert.And;

            // we're looking for either a) a sole bool-valued feature flag or
            // b) a bool parameter passed directly in args; if either comes out to
            // a value of true, send back an AppInsightsTelemetryWorker, otherwise
            // send back NullTelemetryWorker.

            var boolFeatureFlags = args.GetFirst<List<FeatureFlagModel>>() ?? new List<FeatureFlagModel>();
            var boolParameter = args.GetFirst<bool?>();

            // if we don't have any bool feature flags, and if a bool parameter
            // was not passed in, then our default action is to return AppInsightsTelemetryWorker.

            if (!boolFeatureFlags.Any() && boolParameter == null) return new AppInsightsTelemetryWorker(prefix, resolver);

            // we don't have any bool feature flags but have a bool parameter, so return
            // AI or Null telemetry worker depending on the parameter value;

            if (!boolFeatureFlags.Any())
            {
                return boolParameter == true
                       ? new AppInsightsTelemetryWorker(prefix, resolver)
                       : new NullTelemetryWorker();
            }

            // we have one or more bool feature flags (and no bool parameters), so
            // process each the feature flags according to the assert option.

            // if we're asserting OR, return AI worker if any of the flags are true,
            // otherwise return the null worker.

            if (assertOption == FeatureFlagBooleanAssert.Or)
            {
                return boolFeatureFlags.Any(f => (bool?)f.Value ?? false)
                       ? new AppInsightsTelemetryWorker(prefix, resolver)
                       : new NullTelemetryWorker();
            }

            // if we're asserting AND, return AI worker if all of the flags are true,
            // otherwise return the null worker.

            if (assertOption == FeatureFlagBooleanAssert.And)
            {
                return boolFeatureFlags.All(f => (bool?)f.Value ?? false)
                       ? new AppInsightsTelemetryWorker(prefix, resolver)
                       : new NullTelemetryWorker();
            }

            // we're asserting NOT, so return AI worker if all the flags are false,
            // otherwise return the null worker.

            return boolFeatureFlags.All(f => !((bool?)f.Value ?? false))
                   ? new AppInsightsTelemetryWorker(prefix, resolver)
                   : new NullTelemetryWorker();
        }
    }
}
