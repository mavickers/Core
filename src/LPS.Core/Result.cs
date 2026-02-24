using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LPS.Core
{
    public class Result
    {
        protected readonly Dictionary<string, string> _data = new();
        protected readonly object DataLock = new();

        public ResultError Error { get; protected set; }
        public bool IsSuccess { get; protected set; }
        public bool IsFailure => !IsSuccess;
        public IDictionary<string, string> Data { get { lock (DataLock) return new ReadOnlyDictionary<string, string>(_data); } }

        /// <summary>
        /// Simple "Succeeded" or "Failed" text of the result
        /// </summary>
        /// <remarks>
        /// Use this for telemetry messaging
        /// </remarks>
        public string ResultText => IsSuccess ? "Succeeded" : "Failed";

        public class ResultError
        {
            private readonly List<string> _messages = new();
            private Exception _exception;
            private readonly object MessageLock = new();

            public string Code { get; }
            public Exception Exception { get => _exception ?? new Exception($"Unspecified exception, result message = {(string.IsNullOrWhiteSpace(PrimaryMessage) ? "N/A" : PrimaryMessage)}"); private set => _exception = value; }
            public IList<string> Messages { get { lock (MessageLock) return _messages.AsReadOnly(); } }
            public string PrimaryMessage { get; set; }
            public string SecondaryMessage { get; set; }

            public static ResultError Aborted { get; } = new("Aborted", "Operation was aborted");
            public static ResultError MissingDependency { get; } = new("Missing Dependency", "Unable to locate dependency");
            public static ResultError None { get; } = new("No Error", "N/A");
            public static ResultError NotFound { get; } = new("Not Found", "Value was not found");
            public static ResultError NotReady { get; } = new("Not Ready", "Not ready to perform operation");
            public static ResultError NotSupported { get; } = new("Not Supported", "Requested operation is not supported");
            public static ResultError NullValue { get; } = new("Null Value", "Null values not permitted");
            public static ResultError OperationFailed { get; } = new("Operation Failed", "Operation was not successful");
            public static ResultError ThrownException { get; } = new("Exception Thrown", "An exception was thrown");
            public static ResultError TypeMismatch { get; } = new("Type Mismatch", "Compared types did not match or were not compatible");
            public static ResultError Unavailable { get; } = new("Result Unavailable", "Result is not available or operation was not evaluated");
            public static ResultError Unspecified { get; } = new("Unspecified Error", "No error details available");
            public static ResultError ValueError { get; } = new("Value Error", "Value is in an errored state");

            private ResultError(string code, string primaryMessage)
            {
                Code = code;
                PrimaryMessage = primaryMessage;
            }

            public ResultError WithException(Exception exception)
            {
                Exception = exception ?? throw new ArgumentNullException(nameof(exception));

                return this;
            }

            public ResultError WithMessage(string message)
            {
                if (!string.IsNullOrWhiteSpace(message))
                {
                    lock (MessageLock) _messages.Add(message);
                }

                return this;
            }
        }

        protected Result(bool isSuccess, ResultError error)
        {
            if (error == ResultError.None && isSuccess == false) throw new InvalidOperationException();
            if (error != ResultError.None && isSuccess == true) throw new InvalidOperationException();

            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result<T> Create<T>(T value) => value is not null ? Success(value) : Failure<T>(ResultError.NullValue);

        public static Result Failure() => Failure(ResultError.Unspecified);
        public static Result Failure(ResultError error) => new(false, error);
        public static Result Failure(ResultError error, Exception exception) => new(false, error.WithException(exception));
        public static Result Init(bool isSuccessful = false) => new(isSuccessful, ResultError.Unavailable);
        public static Result Success() => new(true, ResultError.None);

        public static Result<T> Failure<T>(ResultError error) => new(default, false, error);
        public static Result<T> Failure<T>(T value, ResultError error) => new(value, false, error);
        public static Result<T> Failure<T>(ResultError error, Exception exception) => new(default, false, error.WithException(exception));
        public static Result<T> Failure<T>(T value, ResultError error, Exception exception) => new(value, false, error.WithException(exception));
        public static Result<T> Init<T>(bool isSuccessful) => new(default, isSuccessful, ResultError.Unavailable);
        public static Result<T> Success<T>(T value) => new(value, true, ResultError.None);

        public Result Failed()
        {
            IsSuccess = false;

            return this;
        }

        /// <summary>
        /// Try-like syntax for capturing a Result
        /// </summary>
        /// <param name="operationResult"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static bool IsSuccessful(Result operationResult, out Result result)
        {
            result = operationResult;

            return result.IsSuccess;
        }

        /// <summary>
        /// Try-like syntax for capturing a Result&lt;T&gt;
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="operationResult"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static bool IsSuccessful<T>(Result<T> operationResult, out Result<T> result)
        {
            result = operationResult;

            return result.IsSuccess;
        }

        public Result Succeeded()
        {
            IsSuccess = true;

            return this;
        }

        public Result WithData(string key, string value)
        {
            lock (DataLock)
            {
                if (string.IsNullOrEmpty(key)) return this;
                if (_data.ContainsKey(key)) return this;

                _data.Add(key, value);
            }

            return this;
        }

        public Result WithError(ResultError error, Exception exception = null)
        {
            Error = error ?? ResultError.Unspecified;

            if (exception != null) Error.WithException(exception);

            return this;
        }
    }

    public class Result<T> : Result
    {
        private T _value { get; set; }

        protected internal Result(T value, bool isSuccess, ResultError error) : base(isSuccess, error) => _value = value;

        public T Value => _value! ?? throw new InvalidOperationException("Result has no value");

        public static implicit operator Result<T>(T value) => Create(value);

        public Result<T> Failed(T value)
        {
            _value = value;
            IsSuccess = false;

            return this;
        }

        public Result<T> Succeeded(T value)
        {
            _value = value;
            IsSuccess = true;

            return this;
        }

        public new Result<T> WithData(string key, string value) => (Result<T>)base.WithData(key, value);

        public Result<T> WithValue(T value)
        {
            _value = value;

            return this;
        }
    }
}
