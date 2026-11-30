# Unit Testing

## Framework
- xUnit, FluentAssertions, Moq

## Project Configuration
```xml
<TargetFramework>net10.0</TargetFramework>
<IsTestProject>true</IsTestProject>
<TreatWarningsAsErrors>false</TreatWarningsAsErrors>
```
Test projects target only the latest framework, not multi-target.

## Test Focus
- Public API surface of the library
- Service implementations
- Edge cases and error handling
- Registration extensions (verify services are registered correctly)

## Rules
- Use FluentAssertions over native Assert
- Mock all external dependencies
- Never modify tests to make them pass unless explicitly asked
- Test project references only the library project within the same repository
- Never place test code inside the library project; all tests in `UnitTests/`
