using System.Collections;
using FluentValidation;
using FluentValidation.Validators;

namespace Directorate.Health.Library.FastEndpoints.Validation.Validators;

#pragma warning disable SA1402
// Allow multiple classes in one file for this validator, as it follows the FluentValidation library implementations

/// <summary>
/// Validator for enumerable collections lengths
/// </summary>
/// <typeparam name="T">The type to validate</typeparam>
public class CollectionLengthValidator<T> : PropertyValidator<T, ICollection>, ILengthValidator
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CollectionLengthValidator{T}"/> class.
    /// </summary>
    /// <param name="min"></param>
    /// <param name="max"></param>
    public CollectionLengthValidator(int min, int max)
    {
        Max = max;
        Min = min;

        if (max != -1 && max < min)
        {
            throw new ArgumentOutOfRangeException(nameof(max), "Max should be larger than min.");
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CollectionLengthValidator{T}"/> class.
    /// </summary>
    /// <param name="min"></param>
    /// <param name="max"></param>
    public CollectionLengthValidator(Func<T, int> min, Func<T, int> max)
    {
        MaxFunc = max;
        MinFunc = min;
    }

    /// <inheritdoc />
    public override string Name => "CollectionLengthValidator";

    /// <inheritdoc />
    public int Min { get; }

    /// <inheritdoc />
    public int Max { get; }

    /// <summary>
    /// Delegate to get the minimum value of the collection
    /// </summary>
    public Func<T, int>? MinFunc { get; set; }

    /// <summary>
    /// Delegate to get the maximum value of the collection
    /// </summary>
    public Func<T, int>? MaxFunc { get; set; }

    /// <inheritdoc />
    public override bool IsValid(ValidationContext<T> context, ICollection value)
    {
        if (value == null)
        {
            return true;
        }

        var min = Min;
        var max = Max;

        if (MaxFunc != null && MinFunc != null)
        {
            max = MaxFunc(context.InstanceToValidate);
            min = MinFunc(context.InstanceToValidate);
        }

        var length = value.Count;

        if (length < min || (length > max && max != -1))
        {
            context.MessageFormatter
                   .AppendArgument("MinLength", min)
                   .AppendArgument("MaxLength", max)
                   .AppendArgument("TotalLength", length);

            return false;
        }

        return true;
    }

    /// <inheritdoc />
    protected override string GetDefaultMessageTemplate(string errorCode)
    {
        return Localized(errorCode, Name);
    }
}

/// <inheritdoc />
public class CollectionExactLengthValidator<T> : CollectionLengthValidator<T>, IExactLengthValidator
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CollectionExactLengthValidator{T}"/> class.
    /// </summary>
    /// <param name="length"></param>
    public CollectionExactLengthValidator(int length)
        : base(length, length)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CollectionExactLengthValidator{T}"/> class.
    /// </summary>
    /// <param name="length"></param>
    public CollectionExactLengthValidator(Func<T, int> length)
        : base(length, length)
    {
    }

    /// <inheritdoc />
    public override string Name => "CollectionExactLengthValidator";

    /// <inheritdoc />
    protected override string GetDefaultMessageTemplate(string errorCode)
    {
        return Localized(errorCode, Name);
    }
}

/// <inheritdoc />
public class CollectionMaximumLengthValidator<T> : CollectionLengthValidator<T>, IMaximumLengthValidator
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CollectionMaximumLengthValidator{T}"/> class.
    /// </summary>
    /// <param name="max"></param>
    public CollectionMaximumLengthValidator(int max)
        : base(0, max)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CollectionMaximumLengthValidator{T}"/> class.
    /// </summary>
    /// <param name="max"></param>
    public CollectionMaximumLengthValidator(Func<T, int> max)
        : base(obj => 0, max)
    {
    }

    /// <inheritdoc />
    public override string Name => "CollectionMaximumLengthValidator";

    /// <inheritdoc />
    protected override string GetDefaultMessageTemplate(string errorCode)
    {
        return Localized(errorCode, Name);
    }
}

/// <inheritdoc />
public class CollectionMinimumLengthValidator<T> : CollectionLengthValidator<T>, IMinimumLengthValidator
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CollectionMinimumLengthValidator{T}"/> class.
    /// </summary>
    /// <param name="min"></param>
    public CollectionMinimumLengthValidator(int min)
        : base(min, -1)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CollectionMinimumLengthValidator{T}"/> class.
    /// </summary>
    /// <param name="min"></param>
    public CollectionMinimumLengthValidator(Func<T, int> min)
        : base(min, obj => -1)
    {
    }

    /// <inheritdoc />
    public override string Name => "CollectionMinimumLengthValidator";

    /// <inheritdoc />
    protected override string GetDefaultMessageTemplate(string errorCode)
    {
        return Localized(errorCode, Name);
    }
}

#pragma warning restore SA1402
