# Mission

Template repository for .NET NuGet library packages at Digital Health, Ministry of Health, Iceland. Standardized starting point for developing shared libraries published to the private MRH GitHub Packages feed.

## Purpose
- Consistent structure and coding standards across all shared NuGet libraries
- Ready-to-use CI/CD for build, test, and package publishing
- Rapid bootstrapping of new reusable library packages

## Key Principles
- Clean interfaces with Dependency Inversion Principle
- DI registration via Add* extension methods on IServiceCollection
- Multi-framework targeting: net8.0, net9.0, net10.0
- TryAdd* registrations to prevent duplicate service registrations
- XML documentation on all public types and members
- Libraries are general-purpose and reusable, never application-specific

## Reference Implementations
- Stafraen-Heilsa/template-repo-dotnet-nugetlibrary - canonical template
- Stafraen-Heilsa/library-landlaeknirui-package-nuget - production reference for UI component library
