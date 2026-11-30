# Multi-Framework Targeting

Libraries must support the latest two LTS versions of .NET plus the current version.

## Target Frameworks
```xml
<TargetFrameworks>net8.0;net9.0;net10.0</TargetFrameworks>
```

## Conditional Dependencies
Framework-specific package references use conditional `ItemGroup` elements:
```xml
<ItemGroup Condition="'$(TargetFramework)' == 'net8.0'">
    <!-- net8.0-specific packages -->
</ItemGroup>

<ItemGroup Condition="'$(TargetFramework)' == 'net9.0'">
    <!-- net9.0-specific packages -->
</ItemGroup>

<ItemGroup Condition="'$(TargetFramework)' == 'net10.0'">
    <!-- net10.0-specific packages -->
</ItemGroup>
```

## Test Projects
Test projects target only the latest framework:
```xml
<TargetFramework>net10.0</TargetFramework>
```

## Rules
- Library projects always multi-target; never target a single framework
- Update target frameworks as new .NET versions are released
- Use conditional ItemGroups for framework-specific dependencies
- Test against all target frameworks in CI
- Prefer APIs available across all target frameworks; use conditional compilation (`#if`) sparingly
