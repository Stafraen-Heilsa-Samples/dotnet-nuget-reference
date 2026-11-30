using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Directorate.Health.Library.FastEndpoints.Swagger.Attributes;
using Namotion.Reflection;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace Directorate.Health.Library.FastEndpoints.Swagger.CustomProcessors;

/// <inheritdoc />
/// <summary>
/// Decorates every member that has the attribute [IsoDateTimeAttribute] with a standard text describing the format
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Tests cannot be written at the moment, will be added")]
public class IsoDateTimeAttributeDocumentProcessor : IDocumentProcessor
{
    private readonly Type[] contractTypes;

    /// <summary>
    /// Initializes a new instance of the <see cref="IsoDateTimeAttributeDocumentProcessor"/> class.
    /// </summary>
    /// <param name="contractTypes"></param>
    public IsoDateTimeAttributeDocumentProcessor(Type[] contractTypes)
    {
        this.contractTypes = contractTypes;
    }

    /// <inheritdoc />
    public void Process(DocumentProcessorContext context)
    {
        // Go through every type in the assemblies
        foreach (var contractType in contractTypes)
        {
            // Find the OpenApiSchema for the type but only if the type exists
            if (!context.SchemaResolver.HasSchema(contractType, false))
            {
                continue;
            }

            var schema = context.SchemaResolver.GetSchema(contractType, false);

            // Does the type have the attribute assigned?
            var attrib = contractType.GetCustomAttribute<IsoDateTimeAttribute>();
            if (attrib is null)
            {
                continue;
            }

            // Add the section
            schema.Description += $"<span class=\"input-format\"> <a href=\"https://en.wikipedia.org/wiki/ISO_8601\" target=\"_blank\">Format: ISO 8601 (YYYY-MM-DDThh:mm:ssZ)</a></span>";
        }
    }
}
