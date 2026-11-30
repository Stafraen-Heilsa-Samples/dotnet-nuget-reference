using Directorate.Health.Library.FastEndpoints.Swagger.CustomProcessors;
using FluentAssertions;
using NSwag;
using NSwag.Generation.Processors.Contexts;
using Xunit;

namespace Directorate.Health.Library.FastEndpoints.UnitTests.Library.FastEndpoints.Swagger.CustomProcessors;

public class LogoDocumentProcessorTests
{
    [Fact]
    public void Process_Should_AddParameterToContext()
    {
        var expectedExtensionDict = new Dictionary<string, object?>();
        var expectedContext = new DocumentProcessorContext(new OpenApiDocument(){Info = new OpenApiInfo(){ExtensionData = expectedExtensionDict}}, null, null, null, null, null);

        var underTest = new LogoDocumentProcessor();
        underTest.Process(expectedContext);

        expectedContext.Document.Info.ExtensionData.Should().HaveCount(1).And.Contain(x=> x.Key == "x-logo");
    }
}
