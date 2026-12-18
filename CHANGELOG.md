# Changelog

All notable changes to Pure.Primitives.Materialized are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [1.0.0] — 2026-12-18

### Changed

- **Breaking:** `Equals` now throws `NotSupportedException` on every type, as
  `GetHashCode` and `ToString` already did. This also affects `==` and `!=`
  between two different instances, and `x == null` on a non-null variable: compare
  the `Value` properties, or use `x is null`.

### Fixed

- **Breaking:** `MaterializedTime` and `MaterializedDateTime` no longer drop
  `Nanosecond`. .NET stores time in 100 ns ticks, so the value is rounded down:
  789 ns becomes 700 ns. A `Nanosecond` above 999 now throws
  `ArgumentException`; previously it was ignored.
- **Breaking:** `MaterializedDayOfWeek` now throws `ArgumentException` for a day
  number outside 1–7. Previously 0 became `Sunday`, and 8 or more became an
  undefined `DayOfWeek` value.

---

## [0.2.0] — 2026-11-11

### Added

- Support for `net11.0` (the library now targets `net8.0`, `net9.0`,
  `net10.0` and `net11.0`).

### Changed

- Updated `Pure.Primitives.Abstractions` to 4.4.0.
- Build, publish workflow and devcontainer moved to the .NET 11 SDK.

---

## [0.1.0] — 2025-06-11

### Added

Initial release. `Materialized*` adapters that take a
`Pure.Primitives.Abstractions` interface and expose the corresponding .NET value
through a `Value` property. The wrapped interface is read on every `Value` access:

- **`MaterializedBool`** — takes an `IBool`, exposes a `bool`.
- **`MaterializedChar`** — takes an `IChar`, exposes a `char`.
- **`MaterializedString`** — takes an `IString`, exposes a `string`.
- **`MaterializedNumber<T>`** — takes an `INumber<T>` for any
  `System.Numerics.INumber<T>`, exposes a `T`.
- **`MaterializedGuid`** — takes an `IGuid`, exposes a `Guid`.
- **`MaterializedDate`** — takes an `IDate`, exposes a `DateOnly`.
- **`MaterializedTime`** — takes an `ITime`, exposes a `TimeOnly`.
- **`MaterializedDateTime`** — takes an `IDateTime`, exposes a `DateTime`.
- **`MaterializedDayOfWeek`** — takes an `IDayOfWeek`, exposes a `DayOfWeek`.

All types are `sealed record`s targeting `net8.0`, `net9.0`, and `net10.0`,
and are AOT-compatible.
