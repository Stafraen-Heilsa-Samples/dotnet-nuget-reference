using System.Reflection;
using System.Text;
using Namotion.Reflection;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace Directorate.Health.Library.FastEndpoints.Swagger.CustomProcessors;

/// <inheritdoc />
public class EnumTypeTableDocumentProcessor : IDocumentProcessor
{
    private readonly Type[] enumTypes;

    /// <summary>
    /// Initializes a new instance of the <see cref="EnumTypeTableDocumentProcessor"/> class.
    /// </summary>
    /// <param name="enumTypes">List of all enum types that should have a HTML table generated for them</param>
    public EnumTypeTableDocumentProcessor(Type[] enumTypes)
    {
        this.enumTypes = enumTypes;
    }

    /// <inheritdoc />
    public void Process(DocumentProcessorContext context)
    {
        // Find all the enumeration types in the contract assembly
        foreach (var enumType in this.enumTypes)
        {
            // Find the OpenApiSchema for the type
            if (!context.SchemaResolver.HasSchema(enumType, false))
            {
                continue;
            }

            var schema = context.SchemaResolver.GetSchema(enumType, false);

            // Construct the HTML table for the values
            var table = new StringBuilder("<table><tr><th>Value</th><th>Description</th></tr>");

            // Iterate through all the visible fields of the enum and print out descriptions for every field
            foreach (var fInfo in enumType.GetFields().Where(x => (x.Attributes & FieldAttributes.Literal) != 0))
            {
                var fieldSummary = fInfo.GetXmlDocsSummary();
                var fieldRemarks = fInfo.GetXmlDocsRemarks();
                if (!string.IsNullOrEmpty(fieldRemarks))
                {
                    fieldSummary += $"<remarks>{fieldRemarks}</remarks>";
                }

                table.Append($"<tr><td><code>{fInfo.Name}</code></td><td>{fieldSummary}</td></tr>");
            }

            // Close the table
            table.Append("</table>");
            schema.Description += table.ToString();
        }
    }
}
