global using System;
global using System.Collections.Generic;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public abstract class Result<T>
{
    public abstract bool IsSuccess { get; }

    public abstract T? Value { get; }

    public abstract string? Errorr { get; }

    public static Result<T> Success(T value) => new SuccessResult(value);

    public static Result<T> Failure(string error) => new FailureResult(error);

    public sealed class SuccessResult : Result<T>
    {
        private readonly T _value;

        public SuccessResult(T value)
        {
            _value = value;
        }

        public override T? Value => _value;

        public override bool IsSuccess => true;

        public override string? Errorr => null;
    }

    public sealed class FailureResult(string error) : Result<T>
    {
        public override bool IsSuccess => false;

        public override T? Value => default;

        public override string? Errorr => error;
    }
}
