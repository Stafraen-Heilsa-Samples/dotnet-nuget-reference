using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Directorate.Health.Library.FastEndpoints.Swagger.CustomProcessors;
using FastEndpoints.Swagger;
using Microsoft.Extensions.DependencyInjection;
using NSwag.Generation.AspNetCore;

namespace Directorate.Health.Library.FastEndpoints.Swagger;

/// <summary>
/// Helper methods to register swagger support for fastendpoints
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Extension methods with no coverage value")]
public static class SwaggerExtensions
{
    /// <summary>
    /// Configures swagger correctly for the fastendpoint implementation
    /// </summary>
    /// <param name="services"></param>
    /// <param name="documentSettingsConfiguration">Configuration function for the Swagger document</param>
    /// <param name="allEnumTypesToGenerateTablesForFunc">Function that returns all enums that are included in the external documentation. Enums in this list will get a nice HTML table generated that lists the enum values and their help text.</param>
    /// <param name="contractAssemblies">List of assemblies that contain the externally exposed contract classes. This is used to discover the types for detailed reflection (such as creating tables for enums and extracting the remarks section for types)</param>
    /// <returns>Service collection</returns>
    public static IServiceCollection ConfigureSwagger(
        this IServiceCollection services,
        Action<AspNetCoreOpenApiDocumentGeneratorSettings>? documentSettingsConfiguration = null,
        Func<IEnumerable<Type>>? allEnumTypesToGenerateTablesForFunc = null,
        Assembly[]? contractAssemblies = null)
    {
        services.SwaggerDocument(o =>
                                 {
                                     o.EnableJWTBearerAuth = false; // Disable the JWT Bearer auth
                                     o.ShortSchemaNames = true;
                                     o.UseOneOfForPolymorphism = false;
                                     o.DocumentSettings = s =>
                                                          {
                                                              // Add all the defaults first, this way they can be removed or overwritten later on
                                                              s.OperationProcessors.Add(new CorrelationIdOperationProcessor());
                                                              s.OperationProcessors.Add(new XRoadHeaderOperationProcessor());
                                                              s.OperationProcessors.Add(new FixOneOfRequestBodyOperationProcessor());
                                                              s.DocumentProcessors.Add(new LogoDocumentProcessor());

                                                              var contractAssemblyTypes = contractAssemblies?.SelectMany(x => x.GetTypes()).ToArray();
                                                              if (allEnumTypesToGenerateTablesForFunc != null)
                                                              {
                                                                  s.DocumentProcessors.Add(new EnumTypeTableDocumentProcessor(allEnumTypesToGenerateTablesForFunc().ToArray()));
                                                              }
                                                              else if (contractAssemblyTypes != null)
                                                              {
                                                                  s.DocumentProcessors.Add(new EnumTypeTableDocumentProcessor(contractAssemblyTypes.Where(y => y.IsEnum).ToArray()));
                                                              }

                                                              if (contractAssemblyTypes != null)
                                                              {
                                                                  s.DocumentProcessors.Add(new RemarksTextDocumentProcessor(contractAssemblyTypes));
                                                              }

                                                              // Call the passed in configuration if it was supplied
                                                              documentSettingsConfiguration?.Invoke(s);
                                                          };
                                 });
        return services;
    }
}
