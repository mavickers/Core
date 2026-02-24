using LPS.Core.Telemetry;
using Microsoft.ApplicationInsights.DataContracts;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace LPS.Core.Tests.Telemetry
{
    [TestFixture]
    public class NullTelemetryWorkerTests
    {
        private NullTelemetryWorker _sut;

        [SetUp]
        public void SetUp()
        {
            _sut = new NullTelemetryWorker();
        }

        [Test]
        public void OperationId_IsEmptyGuid()
        {
            Assert.That(_sut.OperationId, Is.EqualTo(Guid.Empty.ToString()));
        }

        [Test]
        public void TrackerId_IsNotEmpty()
        {
            Assert.That(_sut.TrackerId, Is.Not.EqualTo(Guid.Empty));
        }

        [Test]
        public void AllMethods_ReturnSelf()
        {
            Assert.That(_sut.AddData("key", "val"), Is.SameAs(_sut));
            Assert.That(_sut.Clear(), Is.SameAs(_sut));
            Assert.That(_sut.ClearData(), Is.SameAs(_sut));
            Assert.That(_sut.ClearException(), Is.SameAs(_sut));
            Assert.That(_sut.ClearMessage(), Is.SameAs(_sut));
            Assert.That(_sut.ClearPrefix(), Is.SameAs(_sut));
            Assert.That(_sut.If(true), Is.SameAs(_sut));
            Assert.That(_sut.PopPrefix(), Is.SameAs(_sut));
            Assert.That(_sut.PushPrefix("p"), Is.SameAs(_sut));
            Assert.That(_sut.RelateTelemetry(null), Is.SameAs(_sut));
            Assert.That(_sut.RestartTimer(), Is.SameAs(_sut));
            Assert.That(_sut.SendDependency(), Is.SameAs(_sut));
            Assert.That(_sut.SendEvent("evt"), Is.SameAs(_sut));
            Assert.That(_sut.SendEvent(new EventTelemetry()), Is.SameAs(_sut));
            Assert.That(_sut.SendException(), Is.SameAs(_sut));
            Assert.That(_sut.SendException("msg"), Is.SameAs(_sut));
            Assert.That(_sut.SendException(new Exception()), Is.SameAs(_sut));
            Assert.That(_sut.SendException("msg", new Exception()), Is.SameAs(_sut));
            Assert.That(_sut.SendResult(Result.Success()), Is.SameAs(_sut));
            Assert.That(_sut.SendResult("msg", Result.Success()), Is.SameAs(_sut));
            Assert.That(_sut.SendTrace("tr"), Is.SameAs(_sut));
            Assert.That(_sut.SendTrace(new List<string> { "a" }), Is.SameAs(_sut));
            Assert.That(_sut.SendTrace(), Is.SameAs(_sut));
            Assert.That(_sut.SetData("k", "v"), Is.SameAs(_sut));
            Assert.That(_sut.SetData(new Dictionary<string, string>(), "p"), Is.SameAs(_sut));
            Assert.That(_sut.SetDependency(new TrackedDependency()), Is.SameAs(_sut));
            Assert.That(_sut.SetException(new Exception()), Is.SameAs(_sut));
            Assert.That(_sut.SetMessage("m"), Is.SameAs(_sut));
            Assert.That(_sut.SetPrefix("p"), Is.SameAs(_sut));
            Assert.That(_sut.SetPrefixes("a", "b"), Is.SameAs(_sut));
            Assert.That(_sut.SetTrackerId(Guid.NewGuid()), Is.SameAs(_sut));
        }

        [Test]
        public void ReturnValue_ReturnsPassedValue()
        {
            Assert.That(_sut.ReturnValue(42), Is.EqualTo(42));
            Assert.That(_sut.ReturnValue("hello"), Is.EqualTo("hello"));
        }
    }
}
