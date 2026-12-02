using FluentAssertions;
using TouristItineraries.Domain.Common;
using Xunit;

namespace TouristItineraries.Tests.Unit.Common;

public sealed class ResultTests
{
    [Fact]
    public void Success_HasNoErrorsAndIsSuccessTrue()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Failure_WithMultipleErrors_PreservesAllErrors()
    {
        var errors = new[]
        {
            new DomainError("title.required", "Title is required.", ErrorType.Validation),
            new DomainError("stops.minimum", "At least two stops are required.", ErrorType.Validation)
        };

        var result = Result.Failure(errors);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().HaveCount(2);
    }

    [Fact]
    public void GenericFailure_WhenAccessingValue_ThrowsInvalidOperationException()
    {
        var error = new DomainError("not_found", "Missing item.", ErrorType.NotFound);
        var result = Result.Failure<string>(error);

        var act = () => _ = result.Value;

        act.Should().Throw<InvalidOperationException>();
    }
}
