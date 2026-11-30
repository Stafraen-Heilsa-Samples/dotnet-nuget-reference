using Directorate.Health.Library.FastEndpoints.Validation.Validators;
using FluentAssertions;
using FluentValidation;
using Moq;
using Xunit;

namespace Directorate.Health.Library.FastEndpoints.UnitTests.Library.FastEndpoints.Validation.Validators;

public class CollectionLengthValidatorTests
{
    [Fact]
    public void CollectionLengthValidator_MinLargerThanMax_ThrowsException()
    {
        var throwsTest = () => new CollectionLengthValidator<int[]>(5, 1);
        throwsTest.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void CollectionLengthValidator_IsValidWithFuncParams_ExpectTrue()
    {
        var mockValidationContext = new Mock<ValidationContext<int[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionLengthValidator<int[]>(_ => 1, _ => 5);
        var observed = underTest.IsValid(mockValidationContext.Object, new[] { 1, 2, 3, 4, 5 });
        observed.Should().BeTrue();
    }

    [Fact]
    public void CollectionLengthValidator_IsValid_ExpectTrueWhenNull()
    {
        var mockValidationContext = new Mock<ValidationContext<int[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionLengthValidator<int[]>(_ => 1, _ => 5);
        var observed = underTest.IsValid(mockValidationContext.Object, null);
        observed.Should().BeTrue();
    }

    [Fact]
    public void CollectionExactLengthValidator_IsValid_ExpectTrue()
    {
        var mockValidationContext = new Mock<ValidationContext<int[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionExactLengthValidator<int[]>(5);
        var observed = underTest.IsValid(mockValidationContext.Object, new[] { 1, 2, 3, 4, 5 });
        observed.Should().BeTrue();
    }

    [Fact]
    public void CollectionExactLengthValidator_IsValidWithFuncParams_ExpectTrue()
    {
        var mockValidationContext = new Mock<ValidationContext<int[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionExactLengthValidator<int[]>(_ => 5);
        var observed = underTest.IsValid(mockValidationContext.Object, new[] { 1, 2, 3, 4, 5 });
        observed.Should().BeTrue();
    }

    [Fact]
    public void CollectionExactLengthValidator_IsValid_ExpectFalse()
    {
        var mockValidationContext = new Mock<ValidationContext<int[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionExactLengthValidator<int[]>(5);
        var observed = underTest.IsValid(mockValidationContext.Object, new[] {1});
        observed.Should().BeFalse();
    }

    [Fact]
    public void CollectionMaximumLengthValidator_IsValid_ExpectTrue()
    {
        var mockValidationContext = new Mock<ValidationContext<int[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionMaximumLengthValidator<int[]>(5);
        var observed = underTest.IsValid(mockValidationContext.Object, new[] { 1, 2, 3, 4, 5 });
        observed.Should().BeTrue();
    }

    [Fact]
    public void CollectionMaximumLengthValidator_IsValidWithFuncParams_ExpectTrue()
    {
        var mockValidationContext = new Mock<ValidationContext<int[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionMaximumLengthValidator<int[]>(_ => 5);
        var observed = underTest.IsValid(mockValidationContext.Object, new[] { 1, 2, 3, 4, 5 });
        observed.Should().BeTrue();
    }

    [Fact]
    public void CollectionMaximumLengthValidator_IsValid_ExpectFalse()
    {
        var mockValidationContext = new Mock<ValidationContext<int[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionMaximumLengthValidator<int[]>(3);
        var observed = underTest.IsValid(mockValidationContext.Object, new[] {1, 2, 3, 4, 5 });
        observed.Should().BeFalse();
    }

    [Fact]
    public void CollectionMinimumLengthValidator_IsValid_ExpectTrue()
    {
        var mockValidationContext = new Mock<ValidationContext<int[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionMinimumLengthValidator<int[]>(3);
        var observed = underTest.IsValid(mockValidationContext.Object, new[] { 1, 2, 3, 4, 5 });
        observed.Should().BeTrue();
    }

    [Fact]
    public void CollectionMinimumLengthValidator_IsValidWithFuncParams_ExpectTrue()
    {
        var mockValidationContext = new Mock<ValidationContext<int[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionMinimumLengthValidator<int[]>(_ => 3);
        var observed = underTest.IsValid(mockValidationContext.Object, new[] { 1, 2, 3, 4, 5 });
        observed.Should().BeTrue();
    }

    [Fact]
    public void CollectionMinimumLengthValidator_IsValid_ExpectFalse()
    {
        var mockValidationContext = new Mock<ValidationContext<int[]>>(MockBehavior.Strict, [null]);
        var underTest = new CollectionExactLengthValidator<int[]>(5);
        var observed = underTest.IsValid(mockValidationContext.Object, new[] {1});
        observed.Should().BeFalse();
    }


}
