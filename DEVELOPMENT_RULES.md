# SpearShield Development Rules

Version: 1.0

---

## Core Principles

These rules govern all development on SpearShield to ensure code quality, maintainability, and stability.

### Compilation

- Keep every project compiling at all times.
- Never leave placeholder code that prevents compilation.
- Verify the entire solution builds before committing.
- Fix compilation errors immediately.

### Code Organization

- One public class per file.
- Use dependency injection for all external dependencies.
- No hardcoded paths or configuration values.
- All configuration must be loaded from external sources (JSON, environment, etc.).

### Documentation & API Design

- XML documentation (`///`) for all public APIs.
- Write clean, maintainable code.
- Keep methods focused on one responsibility (Single Responsibility Principle).
- Use async/await where appropriate for long-running operations.

### Testing & Error Handling

- Add unit tests for all critical infrastructure.
- Do not silently ignore exceptions.
- Log all errors with sufficient context for debugging.
- Every milestone must end in a runnable application.

### Philosophy

- Prefer correctness over speed.
- Specification is the source of truth.
- When in doubt, refer to MASTER_SPECIFICATION.

---

## Build Order

The following order minimizes technical debt and makes debugging much easier:

1. ✅ Repository structure
2. ✅ Window (UI shell)
3. ✅ Settings (JSON configuration)
4. ✅ Logging (centralized)
5. ✅ Dependency Injection (IoC container)
6. ✅ Video loading (file I/O)
7. ✅ Frame decoding (video codec)
8. ✅ Preview window (playback)
9. ✅ Export pipeline (processing)
10. ✅ Detection (nametag detection)
11. ✅ Tracking (frame-to-frame tracking)
12. ✅ Rendering (replacement rendering)
13. ✅ QA (automated testing)

---

## Commit Strategy

- Keep commits small and focused.
- One feature or fix per commit.
- Commit message format: `[Component] Brief description`
- Example: `[Core] Add configuration loading service`

---

## Milestone Requirements

Every milestone must:

- Implement the specified functionality.
- Maintain a compiling solution.
- Include unit tests for critical logic.
- End in a runnable application (even if minimal).
- Include commit messages explaining changes.

---

## Project Structure

```
SpearShield/
├── src/
│   ├── SpearShield.App/          Main WPF/Avalonia application
│   ├── SpearShield.Core/         Core business logic
│   ├── SpearShield.Video/        Video file handling
│   ├── SpearShield.Detection/    Nametag detection
│   ├── SpearShield.Tracking/     Frame tracking
│   ├── SpearShield.Rendering/    Text rendering
│   ├── SpearShield.QA/           Quality assurance
│   └── SpearShield.Common/       Shared utilities
├── tests/
│   └── SpearShield.Tests/        Unit tests
├── MASTER_SPECIFICATION/         Product specifications
└── DEVELOPMENT_RULES.md          This file
```

---

## Dependency Injection Setup

- Use `Microsoft.Extensions.DependencyInjection`.
- Configure all services in `Startup` or `Program.cs`.
- Inject dependencies via constructor.
- Never create service instances directly (except at composition root).

---

## Configuration Management

- Store configuration in JSON files.
- Load at startup into a `IConfiguration` object.
- Provide typed `IOptions<T>` to services via DI.
- Example locations:
  - `appsettings.json` (default)
  - `appsettings.{Environment}.json` (environment-specific)

---

## Logging

- Use `Microsoft.Extensions.Logging`.
- Log all significant operations.
- Log all exceptions with full context.
- Use appropriate log levels (Debug, Information, Warning, Error, Critical).
- No `Console.WriteLine()` in production code.

---

## Exception Handling

- Catch exceptions at subsystem boundaries.
- Log exceptions before re-throwing.
- Provide user-friendly error messages.
- Never swallow exceptions silently.
- Use custom exceptions for domain-specific errors.

---

## Testing Strategy

- Unit tests for:
  - Configuration loading
  - Logging initialization
  - Service registration
  - Critical business logic
- Integration tests for:
  - Video loading
  - Frame decoding
  - Export pipeline
- Test file naming: `{ComponentName}.Tests.cs`

---

## Performance Considerations

- Memory usage should remain stable over long videos.
- Startup should complete within 5 seconds.
- UI should remain responsive during processing.
- Use async operations for I/O and heavy computation.

---

## Version Management

- SpearShield version: 1.0 Draft
- .NET version: 8.0
- C# version: 12.0
- Update version in all projects consistently.

