# Security

## Code
- Never store secrets, connection strings, or environment-specific configuration in library code
- Parameterized queries only if library performs data access
- No dead code branches or unreachable code
- Explicit formatting for locale-sensitive types: DateTime, DateTimeOffset, Decimal, float, currency
- Wrap third-party library dependencies behind interfaces so consumers are not coupled to specific implementations

## Public API
- Expose clean interfaces, never implementation details
- Validate all public method parameters
- Do not expose internal state through public APIs

## Extension Methods
- Do not apply specialized extensions to base types (string, int, long)
- Restrict extension scope to specific types

## Package Security
- Never include secrets or credentials in NuGet packages
- Keep dependencies minimal to reduce attack surface
- Pin dependency versions to avoid unexpected updates

## Awareness
- OWASP Top 10 2025
- CWE Top 25 Most Dangerous Software Weaknesses
