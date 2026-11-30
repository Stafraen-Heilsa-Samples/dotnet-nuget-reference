# NuGet Package Configuration

## Required .csproj Properties
```xml
<PropertyGroup>
    <PackageId>Digital.Health.Library.{Name}</PackageId>
    <Authors>Digital Health</Authors>
    <Company>Digital Health, Ministry of Health, Iceland</Company>
    <Title>Library.{Name}</Title>
    <PackageDescription>YOUR DESCRIPTION</PackageDescription>
    <PackageTags>Library</PackageTags>
    <PackageOutputPath>./nupkgs</PackageOutputPath>
</PropertyGroup>
```

## Version Properties
```xml
<PropertyGroup>
    <VersionPrefix>0.0.1</VersionPrefix>
    <VersionSuffix>alpha</VersionSuffix>
    <InformationalVersion>0.0.1</InformationalVersion>
</PropertyGroup>
```
Managed by CI pipeline. Never modify manually.

## Package Feed
- Private: https://nuget.pkg.github.com/Stafraen-Heilsa/index.json
- Requires GitHub personal access token with `packages.read` scope for consumers

## Dependencies
- Keep dependencies minimal; only reference what the library actually needs
- Use `Microsoft.Extensions.DependencyInjection.Abstractions` for DI registration
- `FrameworkReference Microsoft.AspNetCore.App` only when library needs `IApplicationBuilder` or ASP.NET Core types
- Framework-specific dependencies use conditional `ItemGroup` elements

## Rules
- PackageId must follow `Digital.Health.Library.{Name}` pattern
- Never include application-specific logic
- Never store secrets, connection strings, or environment-specific configuration
- Never disable TreatWarningsAsErrors in library projects
- Never add project references to projects outside the repository; use NuGet packages
