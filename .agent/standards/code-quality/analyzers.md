# Code Quality Analyzers

All projects configure analyzers directly in their `.csproj` files.

## Required Analyzers
- `Microsoft.CodeAnalysis.NetAnalyzers`
- `SonarAnalyzer.CSharp`
- `StyleCop.Analyzers`
- `StyleCop.CSharp.Async.Rules`

## Build Configuration
- `TreatWarningsAsErrors: true` in both Debug and Release for library projects
- `TreatWarningsAsErrors: false` in test projects
- `GenerateDocumentationFile: true` in library projects
- Ruleset: `global.ruleset` at solution root
- StyleCop config: `stylecop.json` at solution root
- SonarLint config: `SonarLint.xml` at solution root
- Using directives: `outsideNamespace` placement

## Analyzer Configuration
All analyzers configured as private assets with build-time-only inclusion:
```xml
<PackageReference Include="StyleCop.Analyzers" Version="...">
    <PrivateAssets>all</PrivateAssets>
    <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
</PackageReference>
```

## Rules
- All public classes, enums, interfaces, functions, properties must have XML documentation
- Comments describe why, not how
- Code style must match existing solution conventions
- Never suppress analyzer warnings without team discussion
- Test projects are exempt from TreatWarningsAsErrors
