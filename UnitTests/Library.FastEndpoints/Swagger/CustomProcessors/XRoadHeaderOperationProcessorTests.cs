using Directorate.Health.Library.FastEndpoints.Swagger.CustomProcessors;
using FluentAssertions;
using NSwag;
using NSwag.Generation.Processors.Contexts;
using Xunit;

namespace Directorate.Health.Library.FastEndpoints.UnitTests.Library.FastEndpoints.Swagger.CustomProcessors;

public class XRoadHeaderOperationProcessorTests
{
    [Fact]
    public void Process_Should_AddParameterToContext()
    {
        var exepectedOpenApiOperationDescription = new OpenApiOperationDescription { Operation = new OpenApiOperation() };
        var expectedOperationProcessorContext = new OperationProcessorContext(null, exepectedOpenApiOperationDescription, null, null, null, null, null, null);

        var underTest = new XRoadHeaderOperationProcessor();
        var observed = underTest.Process(expectedOperationProcessorContext);
        observed.Should().BeTrue();

        exepectedOpenApiOperationDescription.Operation.Parameters.Should().HaveCount(1).And.Contain(x=> x.Name == "x-road-client");
    }
}
