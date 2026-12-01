namespace TouristItineraries.Domain.Common;

public enum ErrorType
{
    Validation,
    Unauthorized,
    Forbidden,
    NotFound,
    Conflict
}

public sealed record DomainError(string Code, string Message, ErrorType Type);

public class Result
{
    protected Result(bool isSuccess, IReadOnlyList<DomainError> errors)
    {
        if (isSuccess && errors.Count > 0)
        {
            throw new ArgumentException("A successful result cannot contain errors.", nameof(errors));
        }

        if (!isSuccess && errors.Count == 0)
        {
            throw new ArgumentException("A failed result must contain at least one error.", nameof(errors));
        }

        IsSuccess = isSuccess;
        Errors = errors;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public IReadOnlyList<DomainError> Errors { get; }

    public static Result Success() => new(true, Array.Empty<DomainError>());

    public static Result Failure(DomainError error) => new(false, [error]);

    public static Result Failure(IEnumerable<DomainError> errors) => new(false, errors.ToArray());

    public static Result<T> Success<T>(T value) => new(value, true, Array.Empty<DomainError>());

    public static Result<T> Failure<T>(DomainError error) => new(default, false, [error]);

    public static Result<T> Failure<T>(IEnumerable<DomainError> errors) => new(default, false, errors.ToArray());
}

public sealed class Result<T> : Result
{
    private readonly T? _value;

    internal Result(T? value, bool isSuccess, IReadOnlyList<DomainError> errors)
        : base(isSuccess, errors)
    {
        _value = value;
    }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access Value of a failed result.");
}
