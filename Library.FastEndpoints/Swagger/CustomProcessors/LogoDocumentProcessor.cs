using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace Directorate.Health.Library.FastEndpoints.Swagger.CustomProcessors;

/// <inheritdoc />
public class LogoDocumentProcessor : IDocumentProcessor
{
    /// <inheritdoc />
    public void Process(DocumentProcessorContext context)
    {
        var o = new
        {
            url = "https://images.ctfassets.net/8k0h54kbe6bj/6XhCz5Ss17OVLxpXNVDxAO/433389a03560e8c777340c7750a4c012/skjaldarmerki.svg",
            backgroundColor = "white",
            altText = "Directorate of Health logo",
        };
        context.Document.Info.ExtensionData ??= new Dictionary<string, object?>();
        context.Document.Info.ExtensionData.Add(new KeyValuePair<string, object?>("x-logo", o));
    }
}