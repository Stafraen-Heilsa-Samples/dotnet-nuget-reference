using System.Diagnostics.CodeAnalysis;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace Directorate.Health.Library.FastEndpoints.Swagger.CustomProcessors;

/// <inheritdoc />
/// <summary>
/// Fixing internal issue with Swagger and FastEndpoints creating incorrect OneOf relationships
/// when there is only one class, this is a bug in FE
/// https://github.com/FastEndpoints/FastEndpoints/issues/731
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Bug fix taken from official site")]
public class FixOneOfRequestBodyOperationProcessor : IOperationProcessor
{
    /// <inheritdoc />
    public bool Process(OperationProcessorContext context)
    {
        // Fix property schemas on FE endpoints showing as oneOf without discriminator
        var props = context.SchemaResolver
                           .Schemas
                           .SelectMany(x => x.Properties.Values)
                           .Where(x => x.OneOf.Count == 1 &&
                                       x.Discriminator is null);

        foreach (var param in props)
        {
            param.Reference = param.OneOf.Single();
            param.OneOf.Clear();
        }

        return true;
    }
}
