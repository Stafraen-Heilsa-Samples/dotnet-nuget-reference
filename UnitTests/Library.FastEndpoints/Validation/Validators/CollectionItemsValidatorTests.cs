using Directorate.Health.Library.FastEndpoints.Validation.Validators;
using FluentAssertions;
using FluentValidation;
using Moq;
using Xunit;

namespace Directorate.Health.Library.FastEndpoints.UnitTests.Library.FastEndpoints.Validation.Validators;

public class CollectionItemsValidatorTests
{
    [Theory]
    [InlineData("sdf", null, "sdfsdf", "sdfsdfsdf")]
    [InlineData("sdf", "sdfsdf", "    ", "sdfsdfsdf")]
    [InlineData("sdf", "sdfsdf", "", "sdfsdfsdf")]
    public void CollectionItemsNotIsNullOrWhiteSpaceValidator_WhenOneElementIsInvalid_ReturnsFalse(params string[] incomingValues)
    {
        var mockValidationContext = new Mock<ValidationContext<string[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionItemsNotIsNullOrWhiteSpaceValidator<string[]>();
        var observed = underTest.IsValid(mockValidationContext.Object, incomingValues);
        observed.Should().BeFalse();
    }

    [Theory]
    [InlineData("sdf","sdfsdfds", "sdfsdf", "sdfsdfsdf")]
    [InlineData()]
    public void CollectionItemsNotIsNullOrWhiteSpaceValidator_WhenNoElementIsInvalid_ReturnsTrue(params string[] incomingValues)
    {
        var mockValidationContext = new Mock<ValidationContext<string[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionItemsNotIsNullOrWhiteSpaceValidator<string[]>();
        var observed = underTest.IsValid(mockValidationContext.Object, incomingValues);
        observed.Should().BeTrue();
    }

    [Theory]
    [InlineData("sdf", null, "sdfsdf", "sdfsdfsdf")]
    [InlineData("sdf", "sdfsdf", "", "sdfsdfsdf")]
    public void CollectionItemsNotIsNullOrEmptyValidator_WhenOneElementIsInvalid_ReturnsFalse(params string[] incomingValues)
    {
        var mockValidationContext = new Mock<ValidationContext<string[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionItemsNotIsNullOrEmptyValidator<string[]>();
        var observed = underTest.IsValid(mockValidationContext.Object, incomingValues);
        observed.Should().BeFalse();
    }

    [Theory]
    [InlineData("sdf","sdfsdfds", "sdfsdf", "sdfsdfsdf")]
    [InlineData("sdf", "sdfsdf", "    ", "sdfsdfsdf")]
    [InlineData()]
    public void CollectionItemsNotIsNullOrEmptyValidator_WhenNoElementIsInvalid_ReturnsTrue(params string[] incomingValues)
    {
        var mockValidationContext = new Mock<ValidationContext<string[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionItemsNotIsNullOrEmptyValidator<string[]>();
        var observed = underTest.IsValid(mockValidationContext.Object, incomingValues);
        observed.Should().BeTrue();
    }
}
