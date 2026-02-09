# KnockOff Conversion Plan — Rocks.Analysis.IntegrationTests

**Date:** 2026-02-08
**Related Todo:** [KnockOff Gap Analysis](../todos/knockoff-gap-analysis.md)
**Status:** Draft
**Last Updated:** 2026-02-08

---

## Overview

Convert all 63 test files in `src/Rocks.Analysis.IntegrationTests/` from Rocks to KnockOff to discover KnockOff API gaps. Work proceeds in waves from simple to complex.

## Setup

- [ ] Add `KnockOff` NuGet package to the integration test project
- [ ] Verify KnockOff source generator runs alongside (or instead of) Rocks
- [ ] Create initial `[KnockOff<T>]` declarations for Wave 1 types
- [ ] Confirm a single converted test compiles and runs

## Wave 1: Interface Basics (Simplest — validate workflow)

| File | Status | Gaps Found |
|------|--------|------------|
| InterfaceMethodVoidTests.cs | Pending | |
| InterfaceMethodReturnTests.cs | Pending | |
| InterfacePropertyTests.cs | Pending | |
| InterfaceIndexerTests.cs | Pending | |
| ArgTests.cs | Pending | |

## Wave 2: Interface Advanced

| File | Status | Gaps Found |
|------|--------|------------|
| InterfaceMethodVoidWithEventsTests.cs | Pending | |
| InterfaceMethodReturnWithEventsTests.cs | Pending | |
| InterfaceGenericMethodTests.cs | Pending | |
| InterfaceGenericPropertyTests.cs | Pending | |
| InterfaceGenericEventsTests.cs | Pending | |
| InterfaceGenericIndexerTests.cs | Pending | |
| InterfaceStaticVirtualTests.cs | Pending | |
| ExplicitInterfaceImplementationTests.cs | Pending | |

## Wave 3: Abstract Classes

| File | Status | Gaps Found |
|------|--------|------------|
| AbstractClassMethodVoidTests.cs | Pending | |
| AbstractClassMethodReturnTests.cs | Pending | |
| AbstractClassPropertyTests.cs | Pending | |
| AbstractClassIndexerTests.cs | Pending | |
| AbstractClassConstructorTests.cs | Pending | |
| AbstractClassMethodVoidWithEventsTests.cs | Pending | |
| AbstractClassMethodReturnWithEventsTests.cs | Pending | |
| AbstractClassGenericMethodTests.cs | Pending | |
| AbstractClassGenericPropertyTests.cs | Pending | |
| AbstractClassGenericEventsTests.cs | Pending | |
| AbstractClassGenericIndexerTests.cs | Pending | |

## Wave 4: Concrete Classes

| File | Status | Gaps Found |
|------|--------|------------|
| ClassMethodVoidTests.cs | Pending | |
| ClassMethodReturnTests.cs | Pending | |
| ClassPropertyTests.cs | Pending | |
| ClassIndexerTests.cs | Pending | |
| ClassConstructorTests.cs | Pending | |
| ClassMethodVoidWithEventsTests.cs | Pending | |
| ClassMethodReturnWithEventsTests.cs | Pending | |
| ClassGenericMethodTests.cs | Pending | |
| ClassGenericPropertyTests.cs | Pending | |
| ClassGenericEventsTests.cs | Pending | |
| ClassGenericIndexerTests.cs | Pending | |
| VirtualsWithImplementationsTests.cs | Pending | |

## Wave 5: Edge Cases & Advanced Features

| File | Status | Gaps Found |
|------|--------|------------|
| AsynchronousTests.cs | Pending | |
| MethodMemberTests.cs (ref/out/in) | Pending | |
| RefStructTests.cs (Span<T>) | Pending | |
| PointerTests.cs | Pending | |
| ParamsTests.cs | Pending | |
| OptionalArgumentsTests.cs | Pending | |
| GenericTests.cs | Pending | |
| OpenGenericsTests.cs | Pending | |
| ConstraintTests.cs | Pending | |
| RecordTests.cs | Pending | |
| RequiredInitPropertyTests.cs | Pending | |
| DoesNotReturnTests.cs | Blocked | Gap #19: [DoesNotReturn] not propagated (8 skipped) |
| AllowNullTests.cs | Pending | |
| AttributeTests.cs | Pending | |
| NonPublicMemberTests.cs | Pending | |
| VisibilityTests.cs | Pending | |
| ShimTests.cs | Pending | |

## Wave 6: Verification & Multi-Mock

| File | Status | Gaps Found |
|------|--------|------------|
| VerificationTests.cs | Pending | |
| ExpectationExceptionTests.cs | Pending | |
| RockContextTests.cs | Pending | |
| MultipleRockCallsTests.cs | Pending | |
| EventTests.cs | Pending | |
| HttpMessageHandlerTests.cs | Pending | |
| PartialTests.cs | Pending | |
| AnalyzerTests.cs | Pending | |

## Files Not Converted (Infrastructure)

- `MockDefinitions.cs` — Rocks assembly-level `[Rock]` declarations (replaced by `[KnockOff<T>]`)
- `Shared.cs` — Assembly-level test config (parallelization, no changes needed)

## API Mapping Reference

| Rocks | KnockOff |
|-------|----------|
| `[assembly: Rock(typeof(T), ...)]` | `[KnockOff<T>]` on test class |
| `context.Create<TCreateExpectations>()` | `new Stubs.T()` |
| `new TMakeExpectations().Instance()` | `new Stubs.T()` (unconfigured) |
| `expectations.Setups.Method(arg)` | `stub.Method.When(arg).Return(...)` |
| `.ReturnValue(val)` | `.Return(val)` |
| `.Callback(fn)` | `.Return(fn)` / `.Call(fn)` |
| `.ExpectedCallCount(n)` | `.Verify(Called.Exactly(n))` |
| `Arg.Any<T>()` | No matcher needed |
| `Arg.Validate<T>(pred)` | `stub.Method.When(pred).Return(...)` |
| `.RaiseMyEvent(args)` | `stub.MyEvent.Raise(sender, args)` |
| `expectations.Verify()` | `stub.Verify()` / `stub.VerifyAll()` |
| `expectations.Instance(ctorArgs)` | `stub.Object` (class stubs) |

## Conversion Rules

1. **Rocks Create mocks** → KnockOff stubs with `.Verifiable()` + `stub.Verify()`
2. **Rocks Make mocks** → KnockOff stubs with no configuration (default behavior)
3. **RockContext auto-verify** → explicit `stub.Verify()` or `stub.VerifyAll()`
4. **Event raising on method call** → separate `stub.Event.Raise()` call after method invocation
5. When conversion is impossible → **STOP, document gap, move on**

## Risks

- KnockOff may have fundamental incompatibilities with certain C# features
- Some Rocks patterns may not have direct KnockOff equivalents (shims, projected types)
- Volume: 63 files means this is a multi-session effort
