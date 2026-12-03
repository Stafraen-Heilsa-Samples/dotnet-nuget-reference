# Library.FastEndpoints

> **Note:** This repository is a reference implementation of the
> [Stafraen-Heilsa/template-repo-dotnet-nugetlibrary](https://github.com/Stafraen-Heilsa/template-repo-dotnet-nugetlibrary)
> template. It is illustrative only and must not be reused without review.
>
> Package versions in this repository are indicative. They show which packages are used, not which versions to pin. Projects delivered to Stafræn Heilsa must use versions that include the latest security patches and must keep them current, as described in the development handbook (Þróunarhandbók) and technology policy (Tæknistefna).
>
> **Package version format.** This library is versioned `YYYY.MM.DD.HHMM` (build date and time), written into `Directory.Build.props` by the shared `build-and-test-package` action; you never set it by hand. This is the documented exception to the handbook's CalVer `YYYY.0M.0D-breyta` (Þróunarhandbók 6. útg., Viðauki 7): NuGet treats any `-suffix` as a pre-release, so libraries use four numeric parts instead. Builds from branches other than `main` get `-<branch-name>` and are pre-releases for testing only. See `pipeline-reference` for the details.

Nuget package that contains utility methods to standardise the way FastEndpoints is used in C# applications written for the Directorate.

The package contains

* DI registration extensions
* Validators
* Swagger configurations
* Routing and request-binding helpers

Package is only available on the private Directorate Github package repository.

# What is in the package

## Routing and BindFrom Helpers

### BindFrom Route Helper

The package provides a strongly-typed helper for extracting route parameter names from
`FastEndpoints.BindFromAttribute` declarations on request DTOs.

The purpose of this helper is to eliminate hard-coded route parameter strings when configuring
FastEndpoints endpoints, ensuring that routing, request binding, and documentation share a
single source of truth defined by the request model.

#### Why this exists

FastEndpoints requires route templates to be defined using string literals:

```csharp
Get("/device/{deviceId}");
```

When combined with request DTOs that use `[BindFrom]`, this leads to duplicated information
and brittle code during refactoring.

The `BindFrom.Route<TRequest>(...)` helper allows route parameters to be derived directly
from the request DTO instead.

#### Example request DTO

```csharp
public sealed class GetDeviceRequest
{
    [BindFrom("deviceId")]
    public string DeviceId { get; init; } = default!;
}
```

#### Example endpoint configuration

```csharp
public override void Configure()
{
    Get($"/device/{{{BindFrom.Route<GetDeviceRequest>(r => r.DeviceId)}}}");
}
```

#### Resulting route

```
/device/{deviceId}
```

#### Behavior

* Uses the value defined in `BindFromAttribute.Name` when present
* Falls back to the property name when `BindFromAttribute` is not applied
* Enforces compile-time safety using property expressions
* Evaluated once during endpoint configuration (no per-request overhead)

#### When to use

Use this helper when:

* Defining route templates in `Configure()`
* Using `BindFromAttribute` on request DTOs
* Avoiding duplicated route parameter literals
* Refactoring request models frequently

Do **not** use this helper:

* For dynamically generated routes at runtime
* Outside endpoint configuration
* With expressions that do not directly reference a property

---

## Custom Swagger Processors

### CorrelationIdOperationProcessor
Adds header information about the `x-correlation-id` header to all swagger operations.

### XRoadHeaderOperationProcessor
Adds header information about the `x-road-client` header to all swagger operations.

### LogoDocumentProcessor
Adds the directorate logo to the swagger document
![](Docs/logo-processor.png)

### EnumTypeTableDocumentProcessor
Generates informative tables listing all enum values and their associated help text in a
nice HTML formatted table for each emum parameter.

![](Docs/enum-tables.png)

### FixOneOfRequestBodyOperationProcessor
Resolves a bug in the Swagger implementation in the FastEndpoint library that causes
incorrect OneOf relationships for some operations. This bug has been reported.

## Standard registration Methods
`ConfigureSwagger(...)` extension method applies reasonable defaults for the FastEndpoint.Swagger implementation and registers all the Custom processors in the package

```csharp
builder.Services
       .AddFastEndpoints()
       .ConfigureSwagger(
         s =>
         {
             s.Title = "Directorate of Health | Audit API ";
             s.Version = "v1";
         },
         () => typeof(VersionResponse).Assembly.GetTypes().Where(x => x.IsEnum) // Gets all enum types in the public contract assembly
    ); 
```

## Fluent Validation Extensions

### IsValidIsoDate
Validation for fields that accept date and time information in the ISO8601 format.

```csharp
RuleFor(x => x.AccessTimestamp)
    .IsValidIsoDate();
```

### Length validations for ICollection objects
Provides utility methods to validate the length of collections
```csharp
ICollection.Length(100);
ICollection.MinimumLength(100);
ICollection.MaximumLength(100);
```

# How to pull the package

The package is published to the GitHub Packages NuGet feed
`https://nuget.pkg.github.com/Stafraen-Heilsa/index.json`.

Authenticate with your own GitHub account and a personal access token that has only the
`read:packages` scope. Keep the token outside the repository (user-level NuGet configuration,
a secret store, or CI secrets) and never commit it.

### Local workstation

```
dotnet nuget add source "https://nuget.pkg.github.com/Stafraen-Heilsa/index.json" --name github --username <your-github-username> --password <your-personal-access-token>
```

This stores the source in the user-level NuGet configuration (`%APPDATA%\NuGet\NuGet.Config` on Windows), not in the repository.

### CI systems

Store the username and token as secrets in your own CI system, under names of your choosing, and add the source before restoring packages

```yaml
- name: Setup nuget connection
  run: dotnet nuget add source --username ${{ secrets.<your-username-secret> }} --password ${{ secrets.<your-token-secret> }} --store-password-in-clear-text --name github "https://nuget.pkg.github.com/Stafraen-Heilsa/index.json"
```
