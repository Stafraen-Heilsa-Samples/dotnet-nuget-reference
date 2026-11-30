using System.Linq.Expressions;
using System.Reflection;
using FastEndpoints;

namespace Directorate.Health.Library.FastEndpoints;

/// <summary>
/// Provides strongly-typed, reflection-based helpers for accessing values defined
/// by <see cref="BindFromAttribute"/> on FastEndpoints request DTOs.
///
/// <para>
/// This class exists to eliminate hard-coded route parameter strings when configuring
/// endpoints. It allows endpoint routes, request binding, and documentation to share
/// a single source of truth defined by the request DTO.
/// </para>
///
/// <para>
/// The primary use case is building route templates dynamically in <c>Configure()</c>
/// methods, where route parameters must match <see cref="BindFromAttribute"/> names.
/// </para>
///
/// <example>
/// <para>Request DTO:</para>
/// <code>
/// public sealed class GetDeviceRequest
/// {
///     [BindFrom("deviceId")]
///     public string DeviceId { get; init; } = default!;
/// }
/// </code>
///
/// <para>Endpoint configuration:</para>
/// <code>
/// public override void Configure()
/// {
///     Get($"/device/{{{BindFrom.Route&lt;GetDeviceRequest&gt;(r => r.DeviceId)}}}");
/// }
/// </code>
///
/// <para>Generated route:</para>
/// <code>
/// /device/{deviceId}
/// </code>
/// </example>
///
/// <remarks>
/// <para>
/// The helper falls back to the property name when <see cref="BindFromAttribute"/>
/// is not present, ensuring safe defaults and predictable behavior.
/// </para>
///
/// <para>
/// Reflection is performed only during endpoint configuration, not per request,
/// so there is no runtime performance impact on request handling.
/// </para>
/// </remarks>
/// </summary>
public static class BindFrom
{
    /// <summary>
    /// Retrieves the route parameter name defined by <see cref="BindFromAttribute"/>
    /// for a specific request DTO property.
    /// </summary>
    /// <typeparam name="TRequest">
    /// The request DTO type used by the endpoint.
    /// </typeparam>
    /// <para>
    /// This method is intended for use when constructing FastEndpoints route
    /// templates in a strongly-typed manner, avoiding duplication of literal
    /// route parameter names.
    /// </para>
    ///
    /// <example>
    /// <para>Using a property with <see cref="BindFromAttribute"/>:</para>
    /// <code>
    /// public sealed class GetDeviceRequest
    /// {
    ///     [BindFrom("deviceId")]
    ///     public string DeviceId { get; init; } = default!;
    /// }
    /// Get($"/device/{{{BindFrom.Route&lt;GetDeviceRequest&gt;(r => r.DeviceId)}}}");
    /// </code>
    /// <para>Generated route:</para>
    /// <code>
    /// /items/{deviceId}
    /// </code>
    /// </example>
    ///
    /// <example>
    /// <para>Using a property without <see cref="BindFromAttribute"/>:</para>
    /// <code>
    /// public sealed class Request
    /// {
    ///     public int Page { get; init; }
    /// }
    ///
    /// Get($"/items/{{{BindFrom.Route&lt;Request&gt;(r => r.Page)}}}");
    /// </code>
    ///
    /// <para>Generated route:</para>
    /// <code>
    /// /items/{Page}
    /// </code>
    /// </example>
    ///
    /// <param name="propertyExpression">
    /// An expression selecting a public instance property on <typeparamref name="TRequest"/>.
    /// The expression must directly reference a property and must not contain method calls
    /// or computed values.
    /// </param>
    /// <returns>
    /// The value specified in <see cref="BindFromAttribute.Name"/> if present;
    /// otherwise, the name of the referenced property.
    /// </returns>
    ///
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="propertyExpression"/> does not reference a valid
    /// property on <typeparamref name="TRequest"/>.
    /// </exception>
    ///
    /// <remarks>
    /// <para>
    /// This method intentionally returns a string rather than a formatted route
    /// segment. The caller is responsible for wrapping the value in route braces
    /// (<c>{}</c>) to keep route composition explicit and readable.
    /// </para>
    ///
    /// <para>
    /// The use of an expression instead of a string ensures compile-time safety
    /// during refactoring. Renaming the property will automatically propagate
    /// to route generation without runtime errors.
    /// </para>
    /// </remarks>
    /// <returns>
    /// The value defined in <see cref="BindFromAttribute"/>, or the property
    /// name if the attribute is not present.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the expression does not reference a property.
    /// </exception>
    public static string Route<TRequest>(
        Expression<Func<TRequest, object?>> propertyExpression)
    {
        var property = GetProperty(propertyExpression);

        var bindFrom = property.GetCustomAttribute<BindFromAttribute>();

        return bindFrom?.Name ?? property.Name;
    }

    private static PropertyInfo GetProperty<TRequest>(
        Expression<Func<TRequest, object?>> expression)
    {
        if (expression.Body is MemberExpression member)
        {
            return (PropertyInfo)member.Member;
        }

        if (expression.Body is UnaryExpression unary &&
            unary.Operand is MemberExpression unaryMember)
        {
            return (PropertyInfo)unaryMember.Member;
        }

        throw new ArgumentException(
                                    "Expression must reference a property.",
                                    nameof(expression));
    }
}
