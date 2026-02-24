using NUnit.Framework;
using System;

namespace LPS.Core.Tests
{
    [TestFixture]
    public class ResultTests
    {
        [Test]
        public void Success_ReturnsSuccessResult()
        {
            var result = Result.Success();

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.IsFailure, Is.False);
            Assert.That(result.ResultText, Is.EqualTo("Succeeded"));
        }

        [Test]
        public void Failure_ReturnsFailedResult()
        {
            var result = Result.Failure();

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.ResultText, Is.EqualTo("Failed"));
        }

        [Test]
        public void Failure_WithError_SetsError()
        {
            var result = Result.Failure(Result.ResultError.NotFound);

            Assert.That(result.Error.Code, Is.EqualTo("Not Found"));
            Assert.That(result.Error.PrimaryMessage, Is.EqualTo("Value was not found"));
        }

        [Test]
        public void Failure_WithException_SetsException()
        {
            var ex = new InvalidOperationException("test error");
            var result = Result.Failure(Result.ResultError.ThrownException, ex);

            Assert.That(result.Error.Exception, Is.SameAs(ex));
        }

        [Test]
        public void Success_Generic_ReturnsValueAndSuccess()
        {
            var result = Result.Success(42);

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value, Is.EqualTo(42));
        }

        [Test]
        public void Failure_Generic_ReturnsFailure()
        {
            var result = Result.Failure<int>(Result.ResultError.NullValue);

            Assert.That(result.IsFailure, Is.True);
        }

        [Test]
        public void Create_WithNonNull_ReturnsSuccess()
        {
            var result = Result.Create("hello");

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value, Is.EqualTo("hello"));
        }

        [Test]
        public void Create_WithNull_ReturnsNullValueFailure()
        {
            var result = Result.Create<string>(null);

            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Error.Code, Is.EqualTo("Null Value"));
        }

        [Test]
        public void Init_DefaultIsFalse()
        {
            var result = Result.Init();

            Assert.That(result.IsSuccess, Is.False);
        }

        [Test]
        public void WithData_AddsData()
        {
            var result = Result.Success().WithData("key1", "val1");

            Assert.That(result.Data["key1"], Is.EqualTo("val1"));
        }

        [Test]
        public void WithData_DuplicateKey_DoesNotThrow()
        {
            var result = Result.Success().WithData("key1", "val1").WithData("key1", "val2");

            Assert.That(result.Data["key1"], Is.EqualTo("val1"));
        }

        [Test]
        public void WithData_EmptyKey_DoesNotAdd()
        {
            var result = Result.Success().WithData("", "val1");

            Assert.That(result.Data.Count, Is.EqualTo(0));
        }

        [Test]
        public void Succeeded_FlipsFlagToTrue()
        {
            var result = Result.Init().Succeeded();

            Assert.That(result.IsSuccess, Is.True);
        }

        [Test]
        public void Failed_FlipsFlagToFalse()
        {
            var result = Result.Success().Failed();

            Assert.That(result.IsSuccess, Is.False);
        }

        [Test]
        public void IsSuccessful_OutPattern_Works()
        {
            var operationResult = Result.Success();

            Assert.That(Result.IsSuccessful(operationResult, out var captured), Is.True);
            Assert.That(captured.IsSuccess, Is.True);
        }

        [Test]
        public void IsSuccessful_Generic_OutPattern_Works()
        {
            var operationResult = Result.Success(99);

            Assert.That(Result.IsSuccessful(operationResult, out var captured), Is.True);
            Assert.That(captured.Value, Is.EqualTo(99));
        }

        [Test]
        public void WithError_SetsError()
        {
            var result = Result.Init().WithError(Result.ResultError.OperationFailed);

            Assert.That(result.Error.Code, Is.EqualTo("Operation Failed"));
        }

        [Test]
        public void WithError_NullError_SetsUnspecified()
        {
            var result = Result.Init().WithError(null);

            Assert.That(result.Error.Code, Is.EqualTo("Unspecified Error"));
        }

        [Test]
        public void ResultError_WithMessage_AddsMessage()
        {
            var error = Result.ResultError.OperationFailed.WithMessage("extra info");

            Assert.That(error.Messages, Contains.Item("extra info"));
        }

        [Test]
        public void Generic_Succeeded_WithValue()
        {
            var result = Result.Init<string>(false).Succeeded("hello");

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value, Is.EqualTo("hello"));
        }

        [Test]
        public void Generic_Failed_WithValue()
        {
            var result = Result.Success("initial").Failed("error-val");

            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.Value, Is.EqualTo("error-val"));
        }

        [Test]
        public void Generic_WithValue_SetsValue()
        {
            var result = Result.Success("initial").WithValue("updated");

            Assert.That(result.Value, Is.EqualTo("updated"));
        }

        [Test]
        public void Generic_ImplicitOperator_CreatesResult()
        {
            Result<string> result = "implicit";

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value, Is.EqualTo("implicit"));
        }

        [Test]
        public void Generic_WithData_ReturnsSameType()
        {
            var result = Result.Success("test").WithData("k", "v");

            Assert.That(result, Is.InstanceOf<Result<string>>());
            Assert.That(result.Data["k"], Is.EqualTo("v"));
        }
    }
}
