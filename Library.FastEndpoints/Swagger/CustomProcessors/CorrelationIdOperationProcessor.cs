using NJsonSchema;
using NSwag;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace Directorate.Health.Library.FastEndpoints.Swagger.CustomProcessors;

/// <inheritdoc />
public class CorrelationIdOperationProcessor : IOperationProcessor
{
    /// <inheritdoc />
    public bool Process(OperationProcessorContext context)
    {
        var p = new OpenApiParameter()
        {
            Name = "x-correlation-id",
            Kind = OpenApiParameterKind.Header,
            IsRequired = false,
            Type = JsonObjectType.String | JsonObjectType.Null,
            Description = "Unique identifier for the request that can be used to correlate with other requests internal and external to the system. Used for tracing requests in error scenarios. If this value is not specified then the API will generate one and return it as a response header.",
        };
        context.OperationDescription.Operation.Parameters.Add(p);
        return true;
    }
}
