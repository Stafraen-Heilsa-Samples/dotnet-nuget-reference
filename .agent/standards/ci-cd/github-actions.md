# GitHub Actions CI/CD

Library repos use a single workflow file, not the numbered convention used by backend services.

## Workflow File
Named after the library: `.github/workflows/library.{name}.yml`

## Triggers
```yaml
on:
  push:
  pull_request:
    branches:
      - main
      - release/*
  workflow_dispatch:
```

## Jobs

### build
Build, test, and prepare the NuGet package:
```yaml
steps:
  - uses: actions/checkout@v4
  - uses: Stafraen-Heilsa/github-actions/.NET/actions/build-and-test-package@main
  - uses: Stafraen-Heilsa/github-actions/.NET/actions/publish-tool@main
  - uses: actions/upload-artifact@v4
```

### package-repo
Push to GitHub Packages (depends on build):
```yaml
steps:
  - uses: actions/download-artifact@v4
  - uses: Stafraen-Heilsa/github-actions/.NET/actions/nuget-push@main
```

## Shared Actions
All from `Stafraen-Heilsa/github-actions/.NET/actions/`:
- `build-and-test-package` - build, test, SonarQube analysis
- `publish-tool` - prepare NuGet package for publishing
- `nuget-push` - push to GitHub Packages feed

## Rules
- One workflow file per library, named `library.{name}.yml`
- Never use numbered workflow convention (that is for backend/frontend services)
- Workflow must NOT build Docker images or deploy to Kubernetes
- Use `dotnet-version: '10.x'` (or latest)
- SonarQube project key: `<sonar-project-key>`
- Package published to private MRH GitHub Packages NuGet feed
