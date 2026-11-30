namespace Directorate.Health.Library.FastEndpoints.Swagger.Attributes;

/// <inheritdoc />
/// <summary>
/// Defines a string property as having to contain a ISO-8601 formatted date
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class IsoDateTimeAttribute : Attribute
{
}
