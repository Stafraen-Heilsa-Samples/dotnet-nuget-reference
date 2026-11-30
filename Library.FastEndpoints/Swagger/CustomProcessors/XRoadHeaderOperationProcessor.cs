using NJsonSchema;
using NSwag;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace Directorate.Health.Library.FastEndpoints.Swagger.CustomProcessors;

/// <inheritdoc />
public class XRoadHeaderOperationProcessor : IOperationProcessor
{
    /// <inheritdoc />
    public bool Process(OperationProcessorContext context)
    {
        var p = new OpenApiParameter()
                {
                    Name = "x-road-client",
                    Kind = OpenApiParameterKind.Header,
                    IsRequired = false,
                    Type = JsonObjectType.String | JsonObjectType.Null,
                    Description = "If connecting through X-Road then this header contains information about the x-road client connecting to the API.",
                };
        context.OperationDescription.Operation.Parameters.Add(p);
        return true;
    }
}
