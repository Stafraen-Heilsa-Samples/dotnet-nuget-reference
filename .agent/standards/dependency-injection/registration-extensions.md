# DI Registration Extensions

Every library must provide a registration extensions class as the entry point for consuming applications.

## Required: Add* Method
```csharp
[ExcludeFromCodeCoverage(Justification = "DI Registration methods")]
public static class YourLibraryRegistrationExtensions
{
    public static IServiceCollection AddYourLibrary(this IServiceCollection services)
    {
        services.TryAddTransient<ISampleService, SampleService>();
        return services;
    }
}
```

## Optional: Use* Method (Middleware Pipeline)
Only when library participates in ASP.NET Core middleware pipeline:
```csharp
public static IApplicationBuilder UseYourLibrary(this IApplicationBuilder app)
{
    // Configure middleware or activate pipeline services
    return app;
}
```
Requires `<FrameworkReference Include="Microsoft.AspNetCore.App" />` in `.csproj`.

## Class Conventions
- Class name: `{LibraryName}RegistrationExtensions`
- Must be `public static`
- Mark with `[ExcludeFromCodeCoverage(Justification = "DI Registration methods")]`
- Place in library root namespace: `Digital.Health.Library.{Name}`

## Registration Methods
- Use `TryAddTransient`, `TryAddScoped`, `TryAddSingleton` from `Microsoft.Extensions.DependencyInjection.Extensions`
- `TryAdd*` prevents duplicate registrations when multiple libraries register the same service
- Return the parameter (`IServiceCollection` or `IApplicationBuilder`) for method chaining

## Service Lifetimes
- **Transient** - default for stateless services
- **Scoped** - request-scoped state, database connections
- **Singleton** - expensive shared resources, thread-safe caches

## Rules
- Every library must have exactly one registration extensions class
- Add* methods are always required
- Use* methods are optional, only for middleware pipeline participation
- `FrameworkReference Microsoft.AspNetCore.App` only when Use* methods are present
- Never use `Add*` (non-Try) variants; always use `TryAdd*`
- All registration methods must have XML documentation
