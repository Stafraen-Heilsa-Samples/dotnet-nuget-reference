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

public class RemarksTextDocumentProcessorTests
{
    /// <summary>
    /// This is class summary text
    /// </summary>
    /// <remarks>This is class remarks text</remarks>
    class WithRemarks
    {
        /// <summary>
        /// This is property summary text
        /// </summary>
        /// <remarks>This is property remarks text</remarks>
        public string TestProperty { get; set; }
    }

    /// <summary>
    /// Only summary text for class
    /// </summary>
    class WithoutRemarks
    {
        /// <summary>
        /// Only summary text for property
        /// </summary>
        public string TestProperty { get; set; }
    }

    [Fact]
    public void Process_WhenNoRemarksFound_NoRemarksSectionShouldBeAdded()
    {
        var expectedPrefix = "This is a prefix that should be kept in the description";
        var expectedJsonSchema = new JsonSchema(){Description = expectedPrefix};

        var expectedJsonSchemaResolver = new JsonSchemaResolver(new JsonSchema(), new NewtonsoftJsonSchemaGeneratorSettings());
        expectedJsonSchemaResolver.AddSchema(typeof(WithoutRemarks), false, expectedJsonSchema);

        var expectedExtensionDict = new Dictionary<string, object?>();
        var expectedContext = new DocumentProcessorContext(new OpenApiDocument(){Info = new OpenApiInfo(){ExtensionData = expectedExtensionDict}}, null, null, expectedJsonSchemaResolver, null, null);

        var underTest = new RemarksTextDocumentProcessor([typeof(WithoutRemarks)]);
        underTest.Process(expectedContext);

        expectedJsonSchema.Description.Should().StartWithEquivalentOf(expectedPrefix);
        expectedJsonSchema.Description.Should().HaveLength(expectedPrefix.Length);
        expectedJsonSchema.Description.Should().NotContainEquivalentOf("<span class='remarks'>");
    }
}
