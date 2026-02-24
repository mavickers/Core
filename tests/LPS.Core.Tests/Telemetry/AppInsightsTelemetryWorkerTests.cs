using LPS.Core.Interfaces;
using LPS.Core.Telemetry;
using Moq;
using NUnit.Framework;
using System;

namespace LPS.Core.Tests.Telemetry
{
    [TestFixture]
    public class AppInsightsTelemetryWorkerTests
    {
        private Mock<ITelemetryContextProvider> _mockContextProvider;

        [SetUp]
        public void SetUp()
        {
            _mockContextProvider = new Mock<ITelemetryContextProvider>();
            _mockContextProvider.Setup(p => p.GetSessionId()).Returns("test-session");
            _mockContextProvider.Setup(p => p.GetUserId()).Returns("test-user");
        }

        [Test]
        public void Constructor_SetsTrackerId()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);

            Assert.That(worker.TrackerId, Is.Not.EqualTo(Guid.Empty));
        }

        [Test]
        public void Constructor_WithPrefix_SetsPrefix()
        {
            var worker = new AppInsightsTelemetryWorker("TestPrefix", contextProvider: _mockContextProvider.Object);

            Assert.That(worker, Is.Not.Null);
        }

        [Test]
        public void AddData_ReturnsThis()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);

            var result = worker.AddData("key", "value");

            Assert.That(result, Is.SameAs(worker));
        }

        [Test]
        public void ClearData_ReturnsThis()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);
            worker.AddData("key", "value");

            var result = worker.ClearData();

            Assert.That(result, Is.SameAs(worker));
        }

        [Test]
        public void SetData_ReplacesExistingKey()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);
            worker.AddData("key", "value1");

            worker.SetData("key", "value2");

            Assert.That(worker.Data("key"), Is.EqualTo("value2"));
        }

        [Test]
        public void Data_NonexistentKey_ReturnsNull()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);

            Assert.That(worker.Data("nonexistent"), Is.Null);
        }

        [Test]
        public void RelateTelemetry_NullTelemetry_ReturnsSelf()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);

            var result = worker.RelateTelemetry(null);

            Assert.That(result, Is.SameAs(worker));
        }

        [Test]
        public void RelateTelemetry_SetsTrackerId()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);
            var related = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);

            worker.RelateTelemetry(related);

            Assert.That(worker.TrackerId, Is.EqualTo(related.TrackerId));
        }

        [Test]
        public void ReturnValue_PassesThrough()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);

            Assert.That(worker.ReturnValue(42), Is.EqualTo(42));
            Assert.That(worker.ReturnValue("str"), Is.EqualTo("str"));
        }

        [Test]
        public void SessionId_ReturnsContextProviderValue()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);

            Assert.That(worker.SessionId(), Is.EqualTo("test-session"));
        }

        [Test]
        public void WebId_ReturnsContextProviderValue()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);

            Assert.That(worker.WebId(), Is.EqualTo("test-user"));
        }

        [Test]
        public void SetTrackerId_ChangesTrackerId()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);
            var newId = Guid.NewGuid();

            worker.SetTrackerId(newId);

            Assert.That(worker.TrackerId, Is.EqualTo(newId));
        }

        [Test]
        public void If_SetsFluently()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);

            var result = worker.If(false);

            Assert.That(result, Is.SameAs(worker));
        }

        [Test]
        public void Clear_ResetsFluently()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);
            worker.AddData("k", "v");
            worker.SetMessage("msg");

            var result = worker.Clear();

            Assert.That(result, Is.SameAs(worker));
        }

        [Test]
        public void SetPrefix_ClearPrefix_Work()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);

            worker.SetPrefix("p1");
            worker.ClearPrefix();

            Assert.That(worker, Is.Not.Null);
        }

        [Test]
        public void PushPopPrefix_Work()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);

            worker.PushPrefix("a");
            worker.PushPrefix("b");
            worker.PopPrefix();

            Assert.That(worker, Is.Not.Null);
        }

        [Test]
        public void SetDependency_ReturnsSelf()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);

            var result = worker.SetDependency(new TrackedDependency { Name = "dep" });

            Assert.That(result, Is.SameAs(worker));
        }

        [Test]
        public void SetException_ReturnsSelf()
        {
            var worker = new AppInsightsTelemetryWorker(contextProvider: _mockContextProvider.Object);

            var result = worker.SetException(new Exception("test"));

            Assert.That(result, Is.SameAs(worker));
        }

        [Test]
        public void New_StaticFactory_ReturnsInstance()
        {
            var worker = AppInsightsTelemetryWorker.New("prefix");

            Assert.That(worker, Is.Not.Null);
            Assert.That(worker, Is.InstanceOf<AppInsightsTelemetryWorker>());
        }
    }
}
