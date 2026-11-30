using System.Diagnostics.CodeAnalysis;
using Namotion.Reflection;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace Directorate.Health.Library.FastEndpoints.Swagger.CustomProcessors;

/// <inheritdoc />
/// <summary>
/// Inserts the remarks section for all types if it is present on the type
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Unable to load XML files for unit test library due to exclusions in external library")]
public class RemarksTextDocumentProcessor : IDocumentProcessor
{
    private readonly Type[] contractTypes;

    /// <summary>
    /// Initializes a new instance of the <see cref="RemarksTextDocumentProcessor"/> class.
    /// </summary>
    /// <param name="contractTypes"></param>
    public RemarksTextDocumentProcessor(Type[] contractTypes)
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

            var remarksText = contractType.GetXmlDocsRemarks();
            if (!string.IsNullOrWhiteSpace(remarksText))
            {
                schema.Description += $"<remarks>{remarksText}</remarks>";
            }
        }
    }
}
