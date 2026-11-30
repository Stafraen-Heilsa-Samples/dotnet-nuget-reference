using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Directorate.Health.Library.FastEndpoints;

/// <summary>
/// Helper methods that ensure a consistent registration of the fast endpoint library
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Extension method, UseFastEndpoints(...), is so complex that it is impractical to test")]
public static class FastEndpointsRegistrationExtensions
{
    /// <summary>
    /// Configures and registers FastEndpoints middleware for the given <see cref="IApplicationBuilder"/> instance,
    /// applying standardized defaults for serialization, error handling, and HTTP verb handling.
    /// </summary>
    /// <param name="app">
    /// The <see cref="IApplicationBuilder"/> instance to which FastEndpoints middleware and configuration are applied.
    /// </param>
    /// <param name="configAction">
    /// An optional delegate used to perform additional FastEndpoints configuration.
    /// This action is invoked after default settings have been applied, allowing for overrides and extensions.
    /// </param>
    /// <param name="disableHeadSupport">
    /// When set to <see langword="true"/>, disables automatic <c>HEAD</c> endpoint registration and
    /// middleware processing for <c>HEAD</c> requests.
    /// Defaults to <see langword="false"/>, which automatically enables HEAD support for all GET endpoints.
    /// </param>
    /// <returns>
    /// The same <see cref="IApplicationBuilder"/> instance, allowing fluent method chaining.
    /// </returns>
    /// <remarks>
    /// <para>
    /// This method provides a standardized configuration layer for applications built using the
    /// FastEndpoints framework, ensuring consistent API behavior and JSON serialization settings.
    /// </para>
    /// <para>
    /// Default configuration includes:
    /// </para>
    /// <list type="bullet">
    ///   <item>
    ///     <description>
    ///     Adds a <see cref="JsonStringEnumConverter"/> to ensure that <see langword="enum"/> values are serialized as strings
    ///     instead of numeric values.
    ///     </description>
    ///   </item>
    ///   <item>
    ///     <description>
    ///     Sets <see cref="JsonNamingPolicy.CamelCase"/> for property naming and enables case-insensitive matching
    ///     for incoming JSON data.
    ///     </description>
    ///   </item>
    ///   <item>
    ///     <description>
    ///     Ignores <see langword="null"/> properties during JSON serialization to reduce payload size.
    ///     </description>
    ///   </item>
    ///   <item>
    ///     <description>
    ///     Produces <see cref="ProblemDetails"/> metadata for API error responses, allowing standardized error contracts.
    ///     </description>
    ///   </item>
    ///   <item>
    ///     <description>
    ///     Automatically registers <c>HEAD</c> endpoints for all <c>GET</c> endpoints when <paramref name="disableHeadSupport"/> is <see langword="false"/>.
    ///     This ensures compliance with HTTP HEAD semantics for lightweight status and health checks.
    ///     </description>
    ///   </item>
    ///   <item>
    ///     <description>
    ///     Adds safe <c>HEAD</c> middleware that ensures:
    ///     <list type="number">
    ///       <item><description><c>HEAD</c> requests trigger authorization and filters as <c>GET</c> requests.</description></item>
    ///       <item><description>The response body is suppressed according to HTTP specification.</description></item>
    ///       <item><description>Headers such as <c>Server</c> and <c>X-Powered-By</c> are removed to reduce information exposure.</description></item>
    ///     </list>
    ///     </description>
    ///   </item>
    /// </list>
    /// <para>
    /// If <paramref name="disableHeadSupport"/> is set to <see langword="true"/>, both the automatic HEAD registration
    /// and the HEAD-handling middleware are skipped entirely.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// Thrown if <paramref name="app"/> is <see langword="null"/>.
    /// </exception>
    /// <example>
    /// Example of applying the configuration in an ASP.NET Core application's startup:
    /// <code>
    /// public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    /// {
    ///     app.UseRouting();
    ///
    ///     app.UseFastEndpointsAndConfigure(c =>
    ///     {
    ///         // Override or extend defaults
    ///         c.Endpoints.ShortNames = false;
    ///     }, disableHeadSupport: false);
    ///
    ///     app.UseEndpoints(endpoints =>
    ///     {
    ///         endpoints.MapControllers();
    ///     });
    /// }
    /// </code>
    /// </example>
    public static IApplicationBuilder UseFastEndpointsAndConfigure(
        this IApplicationBuilder app,
        Action<Config>? configAction = null,
        bool disableHeadSupport = false)
    {
        app.UseFastEndpoints(c =>
                             {
                                 // This is necessary to enable correct serialization of Enum values
                                 c.Serializer.Options.Converters.Add(new JsonStringEnumConverter());
                                 c.Serializer.Options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                                 c.Serializer.Options.PropertyNameCaseInsensitive = true;
                                 c.Serializer.Options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;

                                 c.Endpoints.ShortNames = true;

                                 c.Errors.ProducesMetadataType = typeof(ProblemDetails);
                                 c.Errors.UseProblemDetails(p => { p.AllowDuplicateErrors = true; });

                                 // Add HEAD automatically for all GET endpoints, this is so that simple head requests can be made to the API
                                 if (!disableHeadSupport)
                                 {
                                     c.Endpoints.Configurator = ep =>
                                                                {
                                                                    if (ep.Verbs.Any(x => x?.Equals(nameof(Http.GET), StringComparison.InvariantCultureIgnoreCase) ?? false))
                                                                    {
                                                                        ep.AdditionalVerbs(nameof(Http.HEAD));
                                                                    }
                                                                };
                                 }

                                 // If additional configuration action is provided, then call that after setting the
                                 // defaults to allow overriding
                                 configAction?.Invoke(c);
                             });

        if (!disableHeadSupport)
        {
            // Safe HEAD middleware, ensures HEAD requests:
            //   - Still trigger authorization and filters
            //   - Never return a body
            //   - Don’t leak headers
            app.Use(async (context, next) =>
                    {
                        var isHead = HttpMethods.IsHead(context.Request.Method);
                        if (isHead)
                        {
                            // Treat HEAD as GET for routing and authorization
                            context.Request.Method = HttpMethods.Get;

                            await next();

                            // Restore HEAD and remove sensitive headers
                            context.Request.Method = HttpMethods.Head;
                            context.Response.Headers.Remove("Server");
                            context.Response.Headers.Remove("X-Powered-By");

                            // Suppress body output (per HTTP spec)
                            context.Response.Body.SetLength(0);
                        }
                        else
                        {
                            await next();
                        }
                    });
        }

        return app;
    }
}
