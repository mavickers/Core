using LPS.Core.Interfaces;
using LPS.Core.Telemetry;
using Moq;
using NUnit.Framework;

namespace LPS.Core.Tests.Telemetry
{
    [TestFixture]
    public class TelemetryWorkerFacadeTests
    {
        [Test]
        public void Null_ReturnsNullTelemetryWorker()
        {
            var result = TelemetryWorker.Null();

            Assert.That(result, Is.InstanceOf<NullTelemetryWorker>());
        }

        [Test]
        public void Get_NullArgs_ReturnsNewWorker()
        {
            var result = TelemetryWorker.Get(null);

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void Get_WithExistingWorker_ReturnsThatWorker()
        {
            var existing = new NullTelemetryWorker();
            var args = new object[] { existing };

            var result = TelemetryWorker.Get(args);

            Assert.That(result, Is.SameAs(existing));
        }

        [Test]
        public void Get_WithoutWorkerInArgs_ReturnsNewWorker()
        {
            var args = new object[] { "not a worker", 42 };

            var result = TelemetryWorker.Get(args);

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void New_WithPrefixes_ReturnsWorker()
        {
            var result = TelemetryWorker.New("prefix1", "prefix2");

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void New_WithConditionFalse_ReturnsNullWorker()
        {
            // Without Initialize, _resolver is null so it returns NullTelemetryWorker
            var result = TelemetryWorker.New(false);

            Assert.That(result, Is.InstanceOf<NullTelemetryWorker>());
        }
    }
}
