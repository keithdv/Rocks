# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## KnockOff Testing Rules

The purpose of working in this repo is to use Rocks' comprehensive test suite to find gaps in KnockOff. Use the `/knockoff` skill to understand KnockOff's API.

**Critical rules:**
- When you find a KnockOff gap: Stop and describe the gap. Only use an **approved workaround** from the list below.
- When something is missing in the KnockOff skill: Stop and describe what's missing.
- When you don't see how to do something with KnockOff: Stop and describe it.
- **Skipping tests:** Use `[Ignore("KNOCKOFF GAP #N: description")]` attribute on the test method, NOT `Assert.Ignore(...)` inside the body. This preserves the original test code so we don't have to recover it from git later.

### Approved Workarounds

These workarounds have been reviewed and are acceptable when converting tests:

**W1 — Event raising in callback (Gap #1):** Rocks ties event raising to member access (`.RaiseMyEvent(args)`). In KnockOff, raise the event inside a `Call` or `Return` callback instead:
```cs
// Rocks: expectations.Setups.NoParameters().RaiseMyEvent(EventArgs.Empty);
// KnockOff workaround:
stub.NoParameters.Call(() => {
    stub.MyEvent.Raise(stub, EventArgs.Empty);
}).Verifiable();
```
For properties:
```cs
// Rocks: expectations.Setups.GetData.Gets().RaiseMyEvent(EventArgs.Empty);
// KnockOff workaround:
stub.GetData.Get(() => {
    stub.MyEvent.Raise(stub, EventArgs.Empty);
    return default(int);
}).Verifiable();
```

## What Is Rocks

Rocks is a C# mocking library that uses Roslyn source generators to create mocks at compile time (instead of runtime IL generation like Moq/NSubstitute). It generates full C# code that can be debugged and stepped into. The NuGet package bundles three assemblies: `Rocks` (runtime), `Rocks.Analysis` (source generator), and `Rocks.Completions` (IDE refactoring).

## Build and Test Commands

The solution file is at `src/Rocks.slnx`. All commands should be run from the `src/` directory or use that path.

```bash
# Build the entire solution
dotnet build src/Rocks.slnx

# Run all tests
dotnet test src/Rocks.slnx

# Run tests for a specific project
dotnet test src/Rocks.Tests/Rocks.Tests.csproj
dotnet test src/Rocks.Analysis.Tests/Rocks.Analysis.Tests.csproj
dotnet test src/Rocks.Analysis.IntegrationTests/Rocks.Analysis.IntegrationTests.csproj
dotnet test src/Rocks.Completions.Tests/Rocks.Completions.Tests.csproj
dotnet test src/Rocks.Comparisons.Tests/Rocks.Comparisons.Tests.csproj

# Run a single test by filter
dotnet test src/Rocks.Analysis.Tests/Rocks.Analysis.Tests.csproj --filter "FullyQualifiedName~SomeTestName"

# Build the NuGet package (requires Rocks, Rocks.Analysis, and Rocks.Completions to be built first)
dotnet build src/Rocks.Package/Rocks.Package.csproj
```

Build output goes to `src/artifacts/` (uses `UseArtifactsOutput`). There is no solution-level `dotnet build` at the repo root — you must reference `src/Rocks.slnx`.

## Build Configuration

- **Target framework**: `net10.0` (set in `src/Directory.Build.props`); `Rocks.Analysis` and `Rocks.Completions` target `netstandard2.0`
- **C# language version**: `preview` (`LangVersion`)
- **TreatWarningsAsErrors**: `true`
- **Central package management**: versions in `src/Directory.Packages.props`
- **Nullable reference types**: enabled
- **Test framework**: NUnit with `EnableNUnitRunner` (Microsoft.Testing.Platform)
- **Version**: stored in `src/Directory.Build.props` `<Version>` element
- **Coding standards**: enforced by `src/.editorconfig`

## Project Architecture

### Core Libraries (shipped in NuGet package)

- **`Rocks`** — Runtime library consumed by users. Contains attributes (`RockAttribute`, `RockPartialAttribute`), expectation base types, argument matchers (`Arg`), handler infrastructure, and `RockContext`. This is the API users interact with in tests.
- **`Rocks.Analysis`** — The Roslyn incremental source generator (`RockGenerator : IIncrementalGenerator`) and analyzer (`RockAnalyzer`). Targets `netstandard2.0`. Discovers `[Rock]`/`[RockPartial]` attributes and generates mock types at compile time. Key internal structure:
  - `Models/` — `MockModel` validates whether a type can be mocked and builds the data model
  - `Discovery/` — `MockableMethodDiscovery`, `MockablePropertyDiscovery`, `MockableEventDiscovery`, `MockableConstructorDiscovery` — find mockable members on target types
  - `Builders/Create/` — `RockCreateBuilder`, `MockBuilder`, `MockTypeBuilder` and ~30 other builders that emit C# code for "create" mocks (with expectations/verification)
  - `Builders/Make/` — Builders for "make" mocks (no expectations, returns defaults)
  - `Builders/Shim/` — Projected/shim type builders
  - `Descriptors/` — Diagnostic descriptors (ROCK1–ROCK14+)
- **`Rocks.Completions`** — IDE refactoring (code action) to add `[Rock]`/`[RockPartial]` attributes. Targets `netstandard2.0`.

### Test Projects

- **`Rocks.Tests`** — Unit tests for the `Rocks` runtime library
- **`Rocks.Analysis.Tests`** — Unit tests for the source generator. References `Rocks.Analysis` as a normal project (tests generator internals but does NOT run generation)
- **`Rocks.Analysis.IntegrationTests`** — Integration tests that reference `Rocks.Analysis` with `OutputItemType="Analyzer"` so source generation actually runs. Tests verify generated code compiles and works correctly. References `Rocks.Analysis.IntegrationTests.Referenced` for cross-assembly scenarios.
- **`Rocks.Completions.Tests`** — Tests for the IDE refactoring
- **`Rocks.Comparisons.Tests`** — Side-by-side comparison tests of Rocks vs Moq vs NSubstitute

### Other Projects

- **`Rocks.CodeGenerationTest`** — Executable that references ~130+ NuGet packages to verify Rocks can generate mocks for types from real-world libraries. Not a test project — it's a compilation check.
- **`Rocks.Performance`** — BenchmarkDotNet benchmarks for source generator performance
- **`Rocks.Playground`** — Small executable for ad-hoc testing of source generation (references `Rocks.Analysis` as `OutputItemType="Analyzer"`)
- **`Rocks.Scenarios`** — A separate solution (`src/Rocks.Scenarios.slnx`) for manual scenario testing with source generation
- **`Rocks.Package`** — NuGet package assembly project. Bundles `Rocks.dll` (as lib), `Rocks.Analysis.dll` and `Rocks.Completions.dll` (as analyzers).

## Key Concepts for Code Changes

### Source Generator Pipeline
`RockGenerator.Initialize()` → `ForAttributeWithMetadataName` finds `[Rock]`/`[RockPartial]` → `MockModel.Create()` validates type → builder classes emit C# source. The generator is incremental; changes to models/builders affect generated output.

### Two Mock Kinds
- **Create** (`BuildType.Create`): Full mocks with expectation setup, callbacks, return values, call counting, and `Verify()` — generates `{Type}CreateExpectations`
- **Make** (`BuildType.Make`): Stub mocks with no expectations that return default values — generates `{Type}MakeExpectations`

### Diagnostics
ROCK1–ROCK14+ diagnostics are defined in `Rocks.Analysis/Descriptors/`. Each has a corresponding doc file in `docs/` (e.g., `ROCK1 - Cannot Mock Sealed Types.md`). `HelpUrlBuilder` generates URLs pointing to these docs.

### Testing Source Generators
When modifying `Rocks.Analysis`, run both `Rocks.Analysis.Tests` (unit-level) and `Rocks.Analysis.IntegrationTests` (end-to-end with actual generation). The integration tests are the true verification that generated code compiles and works.

### Debugging Generated Code
In `Rocks.Playground` or `Rocks.Analysis.IntegrationTests`, uncomment `EmitCompilerGeneratedFiles`/`CompilerGeneratedFilesOutputPath` in the `.csproj` to write generated source files to disk for inspection.
