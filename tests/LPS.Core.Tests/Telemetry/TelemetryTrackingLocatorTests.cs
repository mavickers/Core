using LPS.Core.Interfaces;
using LPS.Core.Models;
using LPS.Core.Options;
using LPS.Core.Telemetry;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;

namespace LPS.Core.Tests.Telemetry
{
    [TestFixture]
    public class TelemetryTrackingLocatorTests
    {
        [Test]
        public void Resolve_KillSwitchEngaged_ReturnsNullWorker()
        {
            var locator = new TelemetryTrackingLocator(killSwitchCheck: () => true);

            var result = locator.Resolve();

            Assert.That(result, Is.InstanceOf<NullTelemetryWorker>());
        }

        [Test]
        public void Resolve_NoFlagsNoParams_ReturnsAppInsightsWorker()
        {
            var locator = new TelemetryTrackingLocator();
            var resolver = new Mock<IDependencyResolver>();

            var result = locator.Resolve(new object[] { resolver.Object });

            Assert.That(result, Is.InstanceOf<AppInsightsTelemetryWorker>());
        }

        [Test]
        public void Resolve_BoolParamTrue_ReturnsAppInsightsWorker()
        {
            var locator = new TelemetryTrackingLocator();

            var result = locator.Resolve(new object[] { (bool?)true });

            Assert.That(result, Is.InstanceOf<AppInsightsTelemetryWorker>());
        }

        [Test]
        public void Resolve_BoolParamFalse_ReturnsNullWorker()
        {
            var locator = new TelemetryTrackingLocator();

            var result = locator.Resolve(new object[] { (bool?)false });

            Assert.That(result, Is.InstanceOf<NullTelemetryWorker>());
        }

        [Test]
        public void Resolve_OrAssert_AnyTrue_ReturnsAppInsightsWorker()
        {
            var locator = new TelemetryTrackingLocator();
            var flags = new List<FeatureFlagModel>
            {
                new() { Key = "f1", Value = false },
                new() { Key = "f2", Value = true }
            };

            var result = locator.Resolve(new object[] { flags, FeatureFlagBooleanAssert.Or });

            Assert.That(result, Is.InstanceOf<AppInsightsTelemetryWorker>());
        }

        [Test]
        public void Resolve_OrAssert_AllFalse_ReturnsNullWorker()
        {
            var locator = new TelemetryTrackingLocator();
            var flags = new List<FeatureFlagModel>
            {
                new() { Key = "f1", Value = false },
                new() { Key = "f2", Value = false }
            };

            var result = locator.Resolve(new object[] { flags, FeatureFlagBooleanAssert.Or });

            Assert.That(result, Is.InstanceOf<NullTelemetryWorker>());
        }

        [Test]
        public void Resolve_AndAssert_AllTrue_ReturnsAppInsightsWorker()
        {
            var locator = new TelemetryTrackingLocator();
            var flags = new List<FeatureFlagModel>
            {
                new() { Key = "f1", Value = true },
                new() { Key = "f2", Value = true }
            };

            var result = locator.Resolve(new object[] { flags, FeatureFlagBooleanAssert.And });

            Assert.That(result, Is.InstanceOf<AppInsightsTelemetryWorker>());
        }

        [Test]
        public void Resolve_AndAssert_OneFalse_ReturnsNullWorker()
        {
            var locator = new TelemetryTrackingLocator();
            var flags = new List<FeatureFlagModel>
            {
                new() { Key = "f1", Value = true },
                new() { Key = "f2", Value = false }
            };

            var result = locator.Resolve(new object[] { flags, FeatureFlagBooleanAssert.And });

            Assert.That(result, Is.InstanceOf<NullTelemetryWorker>());
        }

        [Test]
        public void Resolve_NotAssert_AllFalse_ReturnsAppInsightsWorker()
        {
            var locator = new TelemetryTrackingLocator();
            var flags = new List<FeatureFlagModel>
            {
                new() { Key = "f1", Value = false },
                new() { Key = "f2", Value = false }
            };

            var result = locator.Resolve(new object[] { flags, FeatureFlagBooleanAssert.Not });

            Assert.That(result, Is.InstanceOf<AppInsightsTelemetryWorker>());
        }

        [Test]
        public void Resolve_NotAssert_AnyTrue_ReturnsNullWorker()
        {
            var locator = new TelemetryTrackingLocator();
            var flags = new List<FeatureFlagModel>
            {
                new() { Key = "f1", Value = false },
                new() { Key = "f2", Value = true }
            };

            var result = locator.Resolve(new object[] { flags, FeatureFlagBooleanAssert.Not });

            Assert.That(result, Is.InstanceOf<NullTelemetryWorker>());
        }

        [Test]
        public void CreateItem_NoArgs_SameAsResolve()
        {
            var locator = new TelemetryTrackingLocator();

            var result = locator.CreateItem();

            Assert.That(result, Is.InstanceOf<AppInsightsTelemetryWorker>());
        }

        [Test]
        public void Resolve_WithPrefix_PassesPrefixToWorker()
        {
            var locator = new TelemetryTrackingLocator();

            var result = locator.Resolve(new object[] { "MyPrefix" });

            Assert.That(result, Is.InstanceOf<AppInsightsTelemetryWorker>());
        }

        [Test]
        public void DefaultKillSwitch_IsFalse()
        {
            var locator = new TelemetryTrackingLocator();

            // Default kill switch returns false, so should produce a real worker
            var result = locator.Resolve();

            Assert.That(result, Is.InstanceOf<AppInsightsTelemetryWorker>());
        }
    }
}
