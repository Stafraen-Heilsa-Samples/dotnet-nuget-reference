using Directorate.Health.Library.FastEndpoints.Validation.Validators;
using FluentAssertions;
using FluentValidation;
using Moq;
using Xunit;

namespace Directorate.Health.Library.FastEndpoints.UnitTests.Library.FastEndpoints.Validation.Validators;

public class Iso8601DateValidatorTests
{
    [Theory]
    [InlineData("2024-06-01T21:22:31.305Z")]
    [InlineData("2024-06-01T21:22:31.305")]
    [InlineData("2024-06-01T21:22:31Z")]
    [InlineData("2024-06-01T21:22:31")]
    [InlineData("2024-06-01T21:22:31.305Z  ")]
    [InlineData("    2024-06-01T21:22:31.305Z  ")]
    [InlineData("    2024-06-01T21:22:31.305Z")]
    public void ValidIsoDates_Should_PassValidation(string dateString)
    {
        var mockValidationContext = new Mock<ValidationContext<string?>>(MockBehavior.Strict, [null]);
        var underTest = new Iso8601DateValidator<string>();

        var observed = underTest.IsValid(mockValidationContext.Object, dateString);

        observed.Should().BeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("2024-06-01")]
    [InlineData("2024-06-01 21:22")]
    [InlineData("2024-06-01T21:22:31.305+00:00")]
    [InlineData("2024-06-01_21:22:31Z")]
    [InlineData("2024-06-01T21:22:31+00:00")]
    [InlineData("2024-06-01T21:22:31+01:00")]
    [InlineData("2024-06-01T21:22:31-08:00")]
    [InlineData("2024-06-01 T 21:22:31.305Z")] // This is a valid date, but the spaces in the string make it invalid
    public void InvalidIsoDates_ShouldNot_PassValidation(string dateString)
    {
        var mockValidationContext = new Mock<ValidationContext<string?>>(MockBehavior.Strict, [null]);
        var underTest = new Iso8601DateValidator<string>();

        var observed = underTest.IsValid(mockValidationContext.Object, dateString);

        observed.Should().BeFalse();
    }
}
