# Tech Stack

## Runtime
- .NET multi-target: `net8.0;net9.0;net10.0`
- C# with nullable reference types and implicit usings

## Namespace Convention
- Assembly name: `Digital.Health.Library.{LibraryName}`
- Root namespace: `Digital.Health.Library.{LibraryName}`
- Package ID: `Digital.Health.Library.{LibraryName}`

## Code Quality
- StyleCop.Analyzers, SonarAnalyzer.CSharp, Microsoft.CodeAnalysis.NetAnalyzers
- StyleCop.CSharp.Async.Rules
- TreatWarningsAsErrors in both Debug and Release
- GenerateDocumentationFile for XML documentation
- Ruleset: `global.ruleset` at solution root
- StyleCop config: `stylecop.json` at solution root

## Testing
- xUnit, FluentAssertions, Moq
- Test project targets single framework (net10.0)
- TreatWarningsAsErrors relaxed in test projects

## Packaging
- Published to private MRH GitHub Packages NuGet feed
- Source: https://nuget.pkg.github.com/Stafraen-Heilsa/index.json
- Version managed by CI pipeline (VersionPrefix, VersionSuffix, InformationalVersion)

## CI/CD
- GitHub Actions with shared actions from Stafraen-Heilsa/github-actions/.NET/actions/
- build-and-test-package for build and test
- publish-tool for package preparation
- nuget-push for publishing to GitHub Packages

## Directorate NuGet Packages (Consumed by Libraries)
Source: https://nuget.pkg.github.com/Stafraen-Heilsa/index.json

Libraries may depend on other Directorate packages:

| Package | Purpose |
|---------|---------|
| Microsoft.Extensions.DependencyInjection.Abstractions | IServiceCollection for DI registration |
| Microsoft.AspNetCore.App (FrameworkReference) | Only when library participates in middleware pipeline |
