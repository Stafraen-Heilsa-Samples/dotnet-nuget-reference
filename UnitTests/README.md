# UnitTests

The unit test project for validating the functionality of the library. In the onion architecture, tests sit outside all layers and verify the behavior of code across the architecture from the outermost perspective. Unit tests ensure that individual components (classes, methods) work correctly in isolation by mocking their dependencies.

This folder contains a single test project that covers the entire library. The test project references the main `Library.FastEndpoints` project directly via a project reference, giving it access to all public (and internal, if configured) types for testing.

---

## Relationship to Other Layers

- **Library Project**: The test project has a direct project reference to `Library.FastEndpoints` and tests its public API surface, including service implementations and registration extensions.
- **CI/CD Pipeline**: The `.github/workflows/` pipeline automatically discovers and executes all tests in this project as part of every build. Tests must pass before a NuGet package can be published.
- **Code Coverage**: SonarCloud analysis excludes this folder (`UnitTests/**`) from code coverage targets. The tests themselves are not measured for coverage - they provide coverage for the library code.

---

## Structure

```
UnitTests/
  UnitTests.csproj       # Test project configuration
  Library.FastEndpoints/ # Test classes, mirroring the library folder structure
```

### UnitTests.csproj

The test project is configured with:

- **Target Framework**: `net9.0` (tests run on a single framework only, unlike the library which multi-targets)
- **IsTestProject**: Set to `true` to identify this as a test project for the SDK and CI tooling
- **TreatWarningsAsErrors**: Set to `false` - relaxed in test projects to allow for typical test patterns
- **Assembly Name**: `Directorate.Health.Library.FastEndpoints.UnitTests`

### Testing Frameworks and Libraries

The following testing libraries are included:

| Package | Purpose |
|---|---|
| **xUnit** | Test framework for writing and organizing tests |
| **FluentAssertions** | Fluent assertion library for readable test validations |
| **Moq** | Mocking framework for isolating dependencies in unit tests |
| **Microsoft.NET.Test.Sdk** | Test SDK required for test discovery and execution |
| **xunit.runner.visualstudio** | Test runner integration for IDE and CI environments |

### Test Naming Convention

Follow the pattern `MethodName_Scenario_ExpectedResult` or `ClassName_MethodName_Scenario_ExpectedResult` for test method names. Group related tests into test classes that mirror the structure of the library.

---

## Do's and Don'ts

### Do

- Write tests for all public methods and behaviors in the library
- Use FluentAssertions for readable and expressive assertions
- Use Moq to mock dependencies and test components in isolation
- Aim for at least 80% code coverage on new code and maintain a minimum of 65% overall coverage as required by MRH standards
- Organize test classes to mirror the library project structure
- Test edge cases, error conditions and boundary values
- Use descriptive test names that clearly communicate what is being tested and the expected outcome
- Keep tests independent - each test should be able to run in isolation without depending on other tests

### Don't

- Do not add integration tests to this project - this is strictly for unit tests. Integration tests should be in a separate project if needed
- Do not reference external services, databases or file systems in unit tests - mock all external dependencies
- Do not share mutable state between tests
- Do not test private methods directly - test them through the public API
- Do not add code analysis packages (StyleCop, SonarAnalyzer) to the test project - these are enforced only on the library project
- Do not set `TreatWarningsAsErrors` to `true` in the test project
