# Project Structure

## Solution Layout
```
Library.{Name}.sln
Library.{Name}/                    # Main library project
  Interfaces/                      # Service contracts and abstractions
  {Feature}/                       # Feature-specific subfolders (as library grows)
  {Name}RegistrationExtensions.cs  # DI registration entry point
  Library.{Name}.csproj            # Project file with NuGet metadata
UnitTests/                         # Unit test project
Docs/                              # Solution-level documentation (optional)
.github/workflows/                 # CI/CD workflow
global.ruleset                     # Shared code analysis ruleset
stylecop.json                      # StyleCop configuration
SonarLint.xml                      # SonarAnalyzer configuration
```

## Naming Conventions
- Repository: `library-{name}-package-nuget`
- Solution file: `Library.{Name}.sln`
- Library project folder: `Library.{Name}/`
- Assembly name: `Digital.Health.Library.{Name}`
- Root namespace: `Digital.Health.Library.{Name}`
- Package ID: `Digital.Health.Library.{Name}`

## Folder Organization
- `Interfaces/` - all public interface definitions (service contracts)
- Feature subfolders as needed when library grows beyond a handful of files
- Implementation files in project root or feature subfolders
- Registration extensions class always at project root

## Key Differences from Backend/Frontend Services
- No `.kube/` folder - libraries are not deployed to Kubernetes
- No `Dockerfile` - libraries are published as NuGet packages
- No onion architecture layers (Clients/, Core/, Managers/, Repositories/) - libraries are self-contained
- Single workflow file named after library, not numbered convention
- Multi-framework targeting instead of single target

## Rules
- One solution file at repository root
- Library project and UnitTests project as direct children of root
- Never add project references to projects outside the repository; use NuGet package references
- Keep the library focused on a single responsibility or cohesive set of related functionality
