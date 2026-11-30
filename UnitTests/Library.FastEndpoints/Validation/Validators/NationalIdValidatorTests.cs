using System.Runtime.InteropServices;
using Directorate.Health.Library.FastEndpoints.Validation.Validators;
using FluentAssertions;
using FluentValidation;
using Moq;
using Xunit;

namespace Directorate.Health.Library.FastEndpoints.UnitTests.Library.FastEndpoints.Validation.Validators;

public class NationalIdValidatorTests
{
    [Theory]
    [InlineData("0101302989")] // Official test persons (gervimenn) published by Registers Iceland
    [InlineData("0101303019")]
    [InlineData("3112992040")] // Synthetic, future-dated (2099). Ensure one is larger than int maximum value (should use long parsing)
    public void ValidNationalId_Should_ReturnTrue(string nationalid)
    {
        Test(true, nationalid);
    }

    [Theory]
    [InlineData("0101302129")] // Gervimenn
    [InlineData("0101302209")]
    [InlineData("0101302399")]
    [InlineData("0101302479")]
    [InlineData("0101302559")]
    [InlineData("0101307789")]
    [InlineData("0101305069")]
    public void FakeButValidNationalId_Should_ReturnTrue(string nationalid)
    {
        Test(true, nationalid);
    }

    [Theory]
    [InlineData("7101992050")] // Synthetic, future-dated (2099) and checksum-valid; not real legal entities
    [InlineData("4112992010")]
    public void CompanyNationalIds_Should_ReturnTrue(string nationalid)
    {
        Test(true, nationalid);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("      ")]
    [InlineData("12345")]
    [InlineData("123456789")]
    [InlineData("1234567890")]
    [InlineData("123456-7890")]
    [InlineData("0123456789")]
    [InlineData("9876543210")]
    [InlineData("9876543210000")]
    [InlineData("abcdefghij")]
    [InlineData("ABCDEFGHIJ")]
    [InlineData("ABCDEFGHIJ ")]
    [InlineData("ABCDE--FGHIJ ")]
    [InlineData("ABCDE--FGHIJ ")]
    [InlineData("٠١٢٣٤٥٦٧٨٩")] // Arabic numbers 0 through 9
    [InlineData("101283AAP9")] // Gervimadur
    public void InvalidNationalId_Should_ReturnFalse(string nationalid)
    {
        Test(false, nationalid);
    }

    private void Test(bool expected, string nationalid)
    {
        var mockValidationContext = new Mock<ValidationContext<string>>(MockBehavior.Strict, [null]);
        var underTest = new NationalIdValidator<string>();
        var observed = underTest.IsValid(mockValidationContext.Object, nationalid);
        if( expected )
        {
            observed.Should().BeTrue();
        }
        else
        {
            observed.Should().BeFalse();
        }
    }
}
