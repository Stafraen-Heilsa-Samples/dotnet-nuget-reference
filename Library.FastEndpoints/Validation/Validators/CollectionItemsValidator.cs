using System.Collections;
using FluentValidation;
using FluentValidation.Validators;

namespace Directorate.Health.Library.FastEndpoints.Validation.Validators;

#pragma warning disable SA1402
// Allow multiple classes in one file for this validator, as it follows the FluentValidation library implementations

/// <inheritdoc />
public class CollectionItemsValidator<T, TItemType> : PropertyValidator<T, ICollection<TItemType>?>
{
    private readonly Func<TItemType, bool> itemNullChecker;

    /// <summary>
    /// Initializes a new instance of the <see cref="CollectionItemsValidator{T, TItemType}"/> class.
    /// </summary>
    /// <param name="itemNullChecker"></param>
    public CollectionItemsValidator(Func<TItemType, bool> itemNullChecker)
    {
        this.itemNullChecker = itemNullChecker;
    }

    /// <inheritdoc />
    public override string Name { get; } = "CollectionItemValidator";

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, ICollection<TItemType>? value)
    {
        if (value is null)
        {
            return true;
        }

        // Iterate over every item and check if it is null or empty
        foreach (var item in value)
        {
            if (itemNullChecker(item))
            {
                return false;
            }
        }

        return true;
    }

    /// <inheritdoc />
    protected override string GetDefaultMessageTemplate(string errorCode)
    {
        return "{PropertyName} must not have any empty or null items.";
    }
}

/// <inheritdoc />
public class CollectionItemsNotIsNullOrWhiteSpaceValidator<T> : CollectionItemsValidator<T, string>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CollectionItemsNotIsNullOrWhiteSpaceValidator{T}"/> class.
    /// </summary>
    public CollectionItemsNotIsNullOrWhiteSpaceValidator()
        : base(string.IsNullOrWhiteSpace)
    {
    }
}

/// <inheritdoc />
public class CollectionItemsNotIsNullOrEmptyValidator<T> : CollectionItemsValidator<T, string>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CollectionItemsNotIsNullOrEmptyValidator{T}"/> class.
    /// </summary>
    public CollectionItemsNotIsNullOrEmptyValidator()
        : base(string.IsNullOrEmpty)
    {
    }
}

#pragma warning restore SA1402
