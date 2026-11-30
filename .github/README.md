# .github

This folder contains GitHub Actions workflow definitions and related automation configuration for the NuGet library project. It resides at the outermost layer of the project and is not part of the onion architecture itself, but provides the essential CI/CD automation that enforces code quality, runs tests and publishes the NuGet package.

In the onion architecture context, this folder acts as infrastructure supporting the development lifecycle rather than being a code layer. It ensures that all code entering the main branch meets the quality standards mandated by the MRH Development Handbook.

---

## Relationship to Other Layers

- **Library Project**: The workflow builds and tests the main library project, runs code analysis (SonarCloud, StyleCop) and packages it as a NuGet package.
- **UnitTests**: The workflow discovers and executes all unit tests in the `UnitTests/` project as part of the build pipeline.
- **Root Configuration Files**: The workflow relies on `global.ruleset`, `stylecop.json` and `SonarLint.xml` at the repository root for code quality enforcement during builds.
- **External Dependencies**: Workflows use shared actions from `Stafraen-Heilsa/github-actions` for standardized build, test and packaging steps.

---

## Structure

### workflows/

Contains the GitHub Actions workflow YAML files that define the CI/CD pipeline.

#### library.fastendpoints.yml

The primary workflow file for building, testing and publishing the NuGet package. The workflow is triggered on:

- All `push` events
- Pull requests targeting `main` and `release/*` branches
- Manual dispatch (`workflow_dispatch`)

The workflow consists of two jobs:

**1. build**
- Checks out the source code
- Runs the `Stafraen-Heilsa/github-actions/.NET/actions/build-and-test-package` shared action which:
  - Restores NuGet packages (including from the private MRH GitHub Packages feed)
  - Builds the solution
  - Runs all unit tests
  - Performs SonarCloud analysis (when enabled)
- Runs the `Stafraen-Heilsa/github-actions/.NET/actions/publish-tool` action to prepare the NuGet package
- Uploads the NuGet package as a build artifact

**2. package-repo**
- Depends on the successful completion of the `build` job
- Downloads the NuGet package artifact
- Pushes the package to the MRH GitHub Packages NuGet feed using the `Stafraen-Heilsa/github-actions/.NET/actions/nuget-push` action

### Naming Convention

Workflow files in MRH library repositories are named after the library itself (e.g., `library.fastendpoints.yml`). This differs from backend service repositories which use the numbered convention (`01-pr-submitted.yml`, `02-pr-approved.yml`). Library repositories have a simpler pipeline since they do not involve Docker image builds or Kubernetes deployments.

---

## Do's and Don'ts

### Do

- Use shared actions from `Stafraen-Heilsa/github-actions` for build, test and packaging steps to maintain consistency across all library repositories
- Pin external actions to version tags (e.g., `@v4`) rather than branch references (`@main` or `@master`)
- Configure SonarCloud analysis with appropriate exclusions (e.g., exclude `UnitTests/**`)
- Set the correct `dotnet-version` matching the latest target framework of the library
- Use repository secrets for sensitive values like `SONAR_TOKEN` and `GITHUB_TOKEN`
- Ensure the `package-repo` job requires `packages: write` and `contents: read` permissions

### Don't

- Do not add Azure deployment or Azure Container Registry integration to library workflows
- Do not include steps that echo the full GitHub context JSON (`toJSON(github)`) as this can cause shell parsing failures
- Do not include direct shell commands other than `echo` or `find` - prefer using shared actions
- Do not hardcode version numbers in the workflow - version management is handled by the shared actions
- Do not add Docker build or Kubernetes deployment steps to library workflows - these belong only in service/backend repositories
- Do not reference external actions using `@main` or `@master` - always use versioned tags
