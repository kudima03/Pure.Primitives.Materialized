# Pure.Primitives.Materialized

Adapters from **Pure** primitive interfaces to concrete .NET values — each `Materialized*` type takes a `Pure.Primitives.Abstractions` interface and exposes the corresponding raw .NET value through a `Value` property.

[![.NET build & test](https://github.com/kudima03/Pure.Primitives.Materialized/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Primitives.Materialized/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.Primitives.Materialized/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Primitives.Materialized/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.Primitives.Materialized)](https://www.nuget.org/packages/Pure.Primitives.Materialized)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

`Pure.Primitives.Materialized` provides `Materialized*` adapters: each one takes a `Pure.Primitives.Abstractions` interface (for example `IBool`) as a constructor argument and exposes the corresponding raw .NET value (for example `bool`) through a property named `Value`.

The `Materialized*` types do **not** implement any `Pure.Primitives.Abstractions` interface, so they cannot be passed where a Pure interface is expected. They are useful at the boundary where Pure values must be turned into plain .NET values (e.g., to hand them to an API that expects `bool`, `string` or `DateTime`).

The wrapped interface is read each time `Value` is accessed. Nothing is evaluated or cached at construction, so reading `Value` repeatedly re-evaluates the wrapped value (see [#186](https://github.com/kudima03/Pure.Primitives.Materialized/issues/186)).

## Types

| Type | Constructor argument | `Value` type |
|------|----------------------|--------------|
| `MaterializedBool` | `IBool` | `bool` |
| `MaterializedChar` | `IChar` | `char` |
| `MaterializedString` | `IString` | `string` |
| `MaterializedNumber<T>` | `INumber<T>` | `T` (a .NET numeric type) |
| `MaterializedGuid` | `IGuid` | `Guid` |
| `MaterializedDate` | `IDate` | `DateOnly` |
| `MaterializedTime` | `ITime` | `TimeOnly` |
| `MaterializedDateTime` | `IDateTime` | `DateTime` |
| `MaterializedDayOfWeek` | `IDayOfWeek` | `DayOfWeek` |

All types are `sealed record`s with no base interface. `Equals()`, `GetHashCode()` and `ToString()` throw `NotSupportedException`.

### Time precision

.NET stores time in 100 ns ticks, so `MaterializedTime` and `MaterializedDateTime` round `Nanosecond` down to a multiple of 100: 789 ns becomes 700 ns. They never round up, so 23:59:59.999999 and 999 ns stays on the same day.

### Invalid values

`MaterializedDate`, `MaterializedTime` and `MaterializedDateTime` throw `ArgumentException` (or the derived `ArgumentOutOfRangeException`) when `Value` is read and a component is out of range. `MaterializedDayOfWeek` maps 1 (Monday) to 7 (Sunday) and throws `ArgumentException` for any other day number.

## Usage

```csharp
using Pure.Primitives.Bool;
using Pure.Primitives.Materialized.Bool;

MaterializedBool materialized = new MaterializedBool(new True());
bool value = materialized.Value; // true
```

## Design Principles

- **Adapter, not implementation** — each `Materialized*` type wraps a Pure interface and exposes a raw .NET value; it does not implement the interface itself.
- **Not eager** — the wrapped value is evaluated on every `Value` access, not at construction.
- **AOT-compatible** — no reflection; fully compatible with Native AOT.

## Dependencies

- [`Pure.Primitives.Abstractions`](https://github.com/kudima03/Pure.Primitives.Abstractions) — Pure primitive interfaces
