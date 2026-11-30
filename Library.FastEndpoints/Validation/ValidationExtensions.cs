using System.Collections;
using System.Diagnostics.CodeAnalysis;
using Directorate.Health.Library.FastEndpoints.Validation.Validators;
using FluentValidation;
using FluentValidation.Validators;

namespace Directorate.Health.Library.FastEndpoints.Validation;

/// <summary>
/// Provides helper methods
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Extension methods with no coverage value")]
public static class ValidationExtensions
{
    /// <summary>
    /// Validates that a given string is an Icelandic National ID string
    /// </summary>
    /// <param name="ruleBuilder"></param>
    /// <typeparam name="T">Type of the context</typeparam>
    /// <returns>True if valid, false otherwise</returns>
    public static IRuleBuilderOptions<T, string?> IsValidNationalId<T>(this IRuleBuilder<T, string?> ruleBuilder)
        => ruleBuilder.SetValidator(new NationalIdValidator<T>());

    /// <summary>
    /// Validates that a given string is an Icelandic National ID string.
    /// Allows for the value to be null, in case the parameter is optional
    /// </summary>
    /// <param name="ruleBuilder"></param>
    /// <typeparam name="T">Type of the context</typeparam>
    /// <returns>True if valid, false otherwise</returns>
    public static IRuleBuilderOptions<T, string?> IsValidNationalIdOrNull<T>(this IRuleBuilder<T, string?> ruleBuilder)
        => ruleBuilder.SetValidator(new NationalIdValidator<T>(allowNullStrings: true));

    /// <summary>
    /// Validates that a given string contains a valid date text in the ISO 8601 format
    /// </summary>
    /// <param name="ruleBuilder"></param>
    /// <typeparam name="T">Type of the context</typeparam>
    /// <returns>True if valid, false otherwise</returns>
    public static IRuleBuilderOptions<T, string?> IsValidIsoDate<T>(this IRuleBuilder<T, string?> ruleBuilder)
        => ruleBuilder.SetValidator(new Iso8601DateValidator<T>());

    /// <summary>
    /// Validates that a given string contains a valid date text in the ISO 8601 format.
    /// Allows for the value to be null, in case the parameter is optional
    /// </summary>
    /// <param name="ruleBuilder"></param>
    /// <typeparam name="T">Type of the context</typeparam>
    /// <returns>True if valid, false otherwise</returns>
    public static IRuleBuilderOptions<T, string?> IsValidIsoDateOrNull<T>(this IRuleBuilder<T, string?> ruleBuilder)
        => ruleBuilder.SetValidator(new Iso8601DateValidator<T>(allowNullStrings: true));

    /// <summary>
    /// Defines a length validator on the current rule builder, but only for ICollection properties.
    /// Validation will fail if the length of the collection is outside of the specified range. The range is inclusive.
    /// </summary>
    /// <typeparam name="T">Type of object being validated</typeparam>
    /// <param name="ruleBuilder">The rule builder on which the validator should be defined</param>
    /// <param name="min"></param>
    /// <param name="max"></param>
    /// <returns>Rulebuilder</returns>
    public static IRuleBuilderOptions<T, ICollection> Length<T>(this IRuleBuilder<T, ICollection> ruleBuilder, int min, int max)
        => ruleBuilder.SetValidator(new CollectionLengthValidator<T>(min, max));

    /// <summary>
    /// Defines a length validator on the current rule builder, but only for ICollection properties.
    /// Validation will fail if the length of the collection is outside of the specified range. The range is inclusive.
    /// </summary>
    /// <typeparam name="T">Type of object being validated</typeparam>
    /// <param name="ruleBuilder">The rule builder on which the validator should be defined</param>
    /// <param name="min"></param>
    /// <param name="max"></param>
    /// <returns>Rulebuilder</returns>
    public static IRuleBuilderOptions<T, ICollection> Length<T>(this IRuleBuilder<T, ICollection> ruleBuilder, Func<T, int> min, Func<T, int> max)
        => ruleBuilder.SetValidator(new CollectionLengthValidator<T>(min, max));

    /// <summary>
    /// Defines a length validator on the current rule builder, but only for ICollection properties.
    /// Validation will fail if the length of the collection is not equal to the length specified.
    /// </summary>
    /// <typeparam name="T">Type of object being validated</typeparam>
    /// <param name="ruleBuilder">The rule builder on which the validator should be defined</param>
    /// <param name="exactLength"></param>
    /// <returns>Rulebuilder</returns>
    public static IRuleBuilderOptions<T, ICollection> Length<T>(this IRuleBuilder<T, ICollection> ruleBuilder, int exactLength)
        => ruleBuilder.SetValidator(new CollectionExactLengthValidator<T>(exactLength));

    /// <summary>
    /// Defines a length validator on the current rule builder, but only for ICollection properties.
    /// Validation will fail if the length of the collection is not equal to the length specified.
    /// </summary>
    /// <typeparam name="T">Type of object being validated</typeparam>
    /// <param name="ruleBuilder">The rule builder on which the validator should be defined</param>
    /// <param name="exactLength"></param>
    /// <returns>Rulebuilder</returns>
    public static IRuleBuilderOptions<T, ICollection> Length<T>(this IRuleBuilder<T, ICollection> ruleBuilder, Func<T, int> exactLength)
        => ruleBuilder.SetValidator(new CollectionExactLengthValidator<T>(exactLength));

    /// <summary>
    /// Defines a length validator on the current rule builder, but only for ICollection properties.
    /// Validation will fail if the length of the collection is larger than the length specified.
    /// </summary>
    /// <typeparam name="T">Type of object being validated</typeparam>
    /// <param name="ruleBuilder">The rule builder on which the validator should be defined</param>
    /// <param name="maximumLength"></param>
    /// <returns>Rulebuilder</returns>
    public static IRuleBuilderOptions<T, ICollection?> MaximumLength<T>(this IRuleBuilder<T, ICollection?> ruleBuilder, int maximumLength)
        => ruleBuilder.SetValidator((IPropertyValidator<T, ICollection?>)new CollectionMaximumLengthValidator<T>(maximumLength));

    /// <summary>
    /// Defines a length validator on the current rule builder, but only for ICollection properties.
    /// Validation will fail if the length of the collection is less than the length specified.
    /// </summary>
    /// <typeparam name="T">Type of object being validated</typeparam>
    /// <param name="ruleBuilder">The rule builder on which the validator should be defined</param>
    /// <param name="minimumLength"></param>
    /// <returns>Rulebuilder</returns>
    public static IRuleBuilderOptions<T, ICollection?> MinimumLength<T>(this IRuleBuilder<T, ICollection?> ruleBuilder, int minimumLength)
        => ruleBuilder.SetValidator((IPropertyValidator<T, ICollection?>)new CollectionMinimumLengthValidator<T>(minimumLength));

    /// <summary>
    /// Validation will fail if any of the strings in the collection does not satisfy string.IsNullOrWhitespace.
    /// </summary>
    /// <typeparam name="T">Type of object being validated</typeparam>
    /// <param name="ruleBuilder">The rule builder on which the validator should be defined</param>
    /// <returns>Rulebuilder</returns>
    public static IRuleBuilderOptions<T, string[]?> NoItemIsNullOrWhitespace<T>(this IRuleBuilder<T, string[]?> ruleBuilder)
        => ruleBuilder.SetValidator(new CollectionItemsNotIsNullOrWhiteSpaceValidator<T>());

    /// <summary>
    /// Validation will fail if any of the strings in the collection does not satisfy string.IsNullOrEmpty.
    /// </summary>
    /// <typeparam name="T">Type of object being validated</typeparam>
    /// <param name="ruleBuilder">The rule builder on which the validator should be defined</param>
    /// <returns>Rulebuilder</returns>
    public static IRuleBuilderOptions<T, string[]?> NoItemIsNullOrEmpty<T>(this IRuleBuilder<T, string[]?> ruleBuilder)
        => ruleBuilder.SetValidator(new CollectionItemsNotIsNullOrEmptyValidator<T>());
}
