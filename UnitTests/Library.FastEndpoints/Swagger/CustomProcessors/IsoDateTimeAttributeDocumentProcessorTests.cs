using Directorate.Health.Library.FastEndpoints.Swagger.Attributes;
using Directorate.Health.Library.FastEndpoints.Swagger.CustomProcessors;
using FluentAssertions;
using NJsonSchema;
using NJsonSchema.Generation;
using NJsonSchema.NewtonsoftJson.Generation;
using NSwag;
using NSwag.Generation.Processors.Contexts;
using Xunit;

namespace Directorate.Health.Library.FastEndpoints.UnitTests.Library.FastEndpoints.Swagger.CustomProcessors;

public class IsoDateTimeAttributeDocumentProcessorTests
{
    class NoAttribute
    {
        public string DateValue { get; set; }
    }

    class WithAttribute
    {
        [IsoDateTime]
        public string DateValue { get; set; }
    }

    //[Fact] // Note these tests must be updated so that they correctly parse the properties of the type
    public void Process_WhenAttributeFound_ShouldAppendHTMLCodeToEndOfDescription()
    {
        var expectedPrefix = "This is a prefix that should be kept in the description";
        var expectedJsonSchema = new JsonSchema(){Description = expectedPrefix};

        var expectedJsonSchemaResolver = new JsonSchemaResolver(new JsonSchema(), new NewtonsoftJsonSchemaGeneratorSettings());
        expectedJsonSchemaResolver.AddSchema(typeof(WithAttribute), false, expectedJsonSchema);

        var expectedExtensionDict = new Dictionary<string, object?>();
        var expectedContext = new DocumentProcessorContext(new OpenApiDocument(){Info = new OpenApiInfo(){ExtensionData = expectedExtensionDict}}, null, null, expectedJsonSchemaResolver, null, null);

        var underTest = new IsoDateTimeAttributeDocumentProcessor([typeof(WithAttribute)]);
        underTest.Process(expectedContext);

        expectedJsonSchema.Description.Should().ContainEquivalentOf("<span class=\"input-format\">");
        expectedJsonSchema.Description.Should().ContainEquivalentOf(expectedPrefix);
        expectedJsonSchema.Description.Length.Should().BeGreaterThan(expectedPrefix.Length);
        expectedJsonSchema.Description.Should().EndWithEquivalentOf("</span>");
    }

    //[Fact]
    public void Process_WhenNoAttributeFound_NoHtmlCodeShouldBeAdded()
    {
        var expectedPrefix = "This is a prefix that should be kept in the description";
        var expectedJsonSchema = new JsonSchema(){Description = expectedPrefix};

        var expectedJsonSchemaResolver = new JsonSchemaResolver(new JsonSchema(), new NewtonsoftJsonSchemaGeneratorSettings());
        expectedJsonSchemaResolver.AddSchema(typeof(NoAttribute), false, expectedJsonSchema);

        var expectedExtensionDict = new Dictionary<string, object?>();
        var expectedContext = new DocumentProcessorContext(new OpenApiDocument(){Info = new OpenApiInfo(){ExtensionData = expectedExtensionDict}}, null, null, expectedJsonSchemaResolver, null, null);

        var underTest = new IsoDateTimeAttributeDocumentProcessor([typeof(NoAttribute)]);
        underTest.Process(expectedContext);

        expectedJsonSchema.Description.Should().NotContainEquivalentOf(expectedPrefix);
        expectedJsonSchema.Description.Should().HaveLength(expectedPrefix.Length);
        expectedJsonSchema.Description.Should().NotContain("<span class=\"input-format\">");
        expectedJsonSchema.Description.Should().NotEndWithEquivalentOf("</span>");
    }
}
