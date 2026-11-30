using Directorate.Health.Library.FastEndpoints.Swagger.CustomProcessors;
using FluentAssertions;
using Moq;
using NJsonSchema;
using NJsonSchema.Generation;
using NJsonSchema.NewtonsoftJson.Generation;
using NSwag;
using NSwag.Generation.Processors.Contexts;
using Xunit;

namespace Directorate.Health.Library.FastEndpoints.UnitTests.Library.FastEndpoints.Swagger.CustomProcessors;

public class EnumTypeTableDocumentProcessorTests
{
    private enum TestEnum
    {
        /// <summary>
        /// The value 1
        /// </summary>
        /// <remarks>Remarks1</remarks>
        Value1,

        /// <summary>
        /// The value 2
        /// </summary>
        Value2,
    }

    [Fact]
    public void Process_WhenEnumsFound_ShouldAppendHTMLTableToEndOfDescription()
    {
        var expectedPrefix = "This is a prefix that should be kept in the description";
        var expectedJsonSchema = new JsonSchema(){Description = expectedPrefix};

        var expectedJsonSchemaResolver = new JsonSchemaResolver(new JsonSchema(), new NewtonsoftJsonSchemaGeneratorSettings());
        expectedJsonSchemaResolver.AddSchema(typeof(TestEnum), false, expectedJsonSchema);

        var expectedExtensionDict = new Dictionary<string, object?>();
        var expectedContext = new DocumentProcessorContext(new OpenApiDocument(){Info = new OpenApiInfo(){ExtensionData = expectedExtensionDict}}, null, null, expectedJsonSchemaResolver, null, null);

        var underTest = new EnumTypeTableDocumentProcessor([typeof(TestEnum)]);
        underTest.Process(expectedContext);

        expectedJsonSchema.Description.Should().StartWithEquivalentOf(expectedPrefix);
        expectedJsonSchema.Description.Length.Should().BeGreaterThan(expectedPrefix.Length);
        expectedJsonSchema.Description.Should().EndWithEquivalentOf("</table>");
    }

    [Fact]
    public void Process_WhenNoEnumsFound_NoHtmlTableShouldBeAdded()
    {
        var expectedPrefix = "This is a prefix that should be kept in the description";
        var expectedJsonSchema = new JsonSchema(){Description = expectedPrefix};

        var expectedJsonSchemaResolver = new JsonSchemaResolver(new JsonSchema(), new NewtonsoftJsonSchemaGeneratorSettings());
        expectedJsonSchemaResolver.AddSchema(typeof(TestEnum), false, expectedJsonSchema);

        var expectedExtensionDict = new Dictionary<string, object?>();
        var expectedContext = new DocumentProcessorContext(new OpenApiDocument(){Info = new OpenApiInfo(){ExtensionData = expectedExtensionDict}}, null, null, expectedJsonSchemaResolver, null, null);

        var underTest = new EnumTypeTableDocumentProcessor([]);
        underTest.Process(expectedContext);

        expectedJsonSchema.Description.Should().StartWithEquivalentOf(expectedPrefix);
        expectedJsonSchema.Description.Should().HaveLength(expectedPrefix.Length);
        expectedJsonSchema.Description.Should().NotContain("</table>");
    }
}
