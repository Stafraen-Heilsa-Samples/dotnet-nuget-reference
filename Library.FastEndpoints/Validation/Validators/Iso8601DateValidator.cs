using System.Globalization;
using FluentValidation;
using FluentValidation.Validators;

namespace Directorate.Health.Library.FastEndpoints.Validation.Validators;

/// <summary>
/// Validates that date fields correspond to the <a href="https://en.wikipedia.org/wiki/ISO_8601" target="_blank">ISO 8601 format, (YYYY-MM-DDThh:mm:ssZ)</a>
/// </summary>
/// <typeparam name="T">Validation Context type, this is the object being validated</typeparam>
public class Iso8601DateValidator<T> : PropertyValidator<T, string?>
{
    private readonly bool allowNullStrings;

    /// <summary>
    /// Initializes a new instance of the <see cref="Iso8601DateValidator{T}"/> class.
    /// </summary>
    /// <param name="allowNullStrings"></param>
    public Iso8601DateValidator(bool allowNullStrings = false)
    {
        this.allowNullStrings = allowNullStrings;
    }

    /// <inheritdoc/>
    public override string Name => "Iso8601DateValidator";

    /// <inheritdoc/>
    public override bool IsValid(ValidationContext<T> context, string? value)
    {
        if (allowNullStrings && value is null)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(value))
        {
            context.MessageFormatter.AppendArgument("DateValue", "[Empty value]");
            return false;
        }

        if (DateTimeOffset.TryParseExact(
                                           value,
                                           ["yyyy-MM-ddTHH:mm:ss", "yyyy-MM-ddTHH:mm:ss.fff", "yyyy-MM-ddTHH:mm:ssZ", "yyyy-MM-ddTHH:mm:ss.fffZ"],
                                           DateTimeFormatInfo.InvariantInfo,
                                           DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal | DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite,
                                           out _))
        {
            return true;
        }

        // Default is a failure
        context.MessageFormatter.AppendArgument("DateValue", value);
        return false;
    }

    /// <inheritdoc />
    protected override string GetDefaultMessageTemplate(string errorCode)
    {
        return "{DateValue} is not a valid ISO-8601 formatted date (yyyy-MM-ddTHH:mm:ss)";
    }
}
