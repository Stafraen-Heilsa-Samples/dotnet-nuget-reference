using FluentValidation;
using FluentValidation.Validators;

namespace Directorate.Health.Library.FastEndpoints.Validation.Validators;

/// <summary>
/// Validates that a string represents a valid icelandic national id
/// </summary>
/// <typeparam name="T">Validation Context type, this is the object being validated</typeparam>
public class NationalIdValidator<T> : PropertyValidator<T, string?>
{
    private readonly bool allowNullStrings;

    /// <summary>
    /// Initializes a new instance of the <see cref="NationalIdValidator{T}"/> class.
    /// </summary>
    /// <param name="allowNullStrings"></param>
    public NationalIdValidator(bool allowNullStrings = false)
    {
        this.allowNullStrings = allowNullStrings;
    }

    /// <inheritdoc/>
    public override string Name => "NationalIdValidator";

    /// <inheritdoc/>
    public override bool IsValid(ValidationContext<T> context, string? value)
    {
        if (allowNullStrings && value is null)
        {
            return true;
        }

        var nationalIdstr = value?.Replace("-", string.Empty);

        // Only length equal to 10, after stripping dash
        if (string.IsNullOrWhiteSpace(nationalIdstr) || nationalIdstr.Length != 10)
        {
            context.MessageFormatter.AppendArgument("NationalIdErrorMessage", "NationalId must be 10 digits long (excluding dashes)");
            return false;
        }

        // If the string is not a number then it cannot be a nationalid
        if (!long.TryParse(nationalIdstr, out _))
        {
            context.MessageFormatter.AppendArgument("NationalIdErrorMessage", "NationalId must only contain numbers (no letters allowed)");
            return false;
        }

        var components = nationalIdstr.Select(c => (int)char.GetNumericValue(c)).ToArray();
        var d1 = components[0];
        var d2 = components[1];
        var m1 = components[2];
        var m2 = components[3];
        var y1 = components[4];
        var y2 = components[5];
        var r1 = components[6];
        var r2 = components[7];
        var p = components[8];
        var c = components[9];

        var isValidDate = ValidateDate(d1, d2, m1, m2, y1, y2, c);
        var isValidRandom = ValidateRandom(r1, r2, c);
        var isValidParity = ValidateParity(d1, d2, m1, m2, y1, y2, r1, r2, p);

        var result = isValidDate && isValidRandom && isValidParity;
        if (!result)
        {
            context.MessageFormatter.AppendArgument("NationalIdErrorMessage", "NationalId must pass integrity check");
        }

        return result;
    }

    /// <inheritdoc />
    protected override string GetDefaultMessageTemplate(string errorCode)
    {
        return "{NationalIdErrorMessage}"; // Override the entire message as we want to produce different messages based on different conditions.
    }

    private static bool ValidateDate(int d1, int d2, int m1, int m2, int y1, int y2, int c)
    {
        var day = (d1 * 10) + d2;
        var month = (m1 * 10) + m2;
        var year = ((c == 0 ? 20 : 19) * 100) + (y1 * 10) + y2;

        return month is >= 1 and <= 12 && day >= 1 && day <= (DateTime.DaysInMonth(year, month) + 40);
    }

    private static bool ValidateRandom(int r1, int r2, int c)
    {
        return r1 is >= 2 and <= 9 && r2 is >= 0 and <= 9 && c is 0 or 9;
    }

    private static bool ValidateParity(int d1, int d2, int m1, int m2, int y1, int y2, int r1, int r2, int p)
    {
        var sum = (3 * d1) + (2 * d2) + (7 * m1) + (6 * m2) + (5 * y1) + (4 * y2) + (3 * r1) + (2 * r2);
        var p0 = sum % 11;
        var expectedParity = (p0 == 0) ? 0 : 11 - p0;

        return p == expectedParity;
    }
}
