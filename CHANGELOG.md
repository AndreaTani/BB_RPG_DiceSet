# Version history

## Version 2.0.0
A major release with a redesigned API. See [Migrating from 1.x to 2.0](https://github.com/AndreaTani/BB_RPG_DiceSet#migrating-from-1x-to-20) for before/after code for every breaking change.

### Breaking changes
- The package targets .NET 10 (`net10.0`) only; apps on .NET 6, 8 or 9 should stay on 1.2.2
- `Label` property replaces `GetLabel()` and `SetLabel()` on `IRollable`, `Die`, `Bonus` and `DiceSet`
- `Min` and `Max` are properties instead of methods on `IRollable`, `Die`, `Bonus`, `DiceSet` and `DiceSetTray`
- `DiceResult` is a `readonly record struct`: `Base`, `Bonus` and `Total` are read-only, results with the same parts are equal, and you create one with `new DiceResult(base, bonus)`
- `ToString()` returns dice notation: `"d20"` for a `Die`, `"+2"`/`"-3"`/`"+0"` for a `Bonus`, the normalized notation for a `DiceSet` (`"d20"` gives `"1d20"`, `"2d6+0"` gives `"2d6"`) and `"[d6, 3d10-4, +15]"` for a `DiceSetTray`
- Dice notation parsing is strict: the whole string must be valid (`"3d6x"` or `"hello d20 world"` are rejected), and `"0d6"`, `"d0"` and numbers too large for an `int` throw `ArgumentException` with an explanation
- `DiceSetTray` no longer inherits `List<IRollable>`: it is a sealed class implementing `IRollable` and `IReadOnlyList<IRollable>`; `Add`, `AddRange`, `Remove`, `Clear`, `Count` and the indexer remain, the other `List` methods are gone
- `DiceSetTray(IRollable)` and `DiceSetTray(List<IRollable>)` are replaced by `DiceSetTray(IEnumerable<IRollable>)` and collection initializers; `AddRange` takes an `IEnumerable<IRollable>`
- `DiceSetTray.RollTray()` returns `IReadOnlyList<DiceResult>`
- `IModifier.Modify` returns `DiceResult` instead of `int`, so modifiers keep the dice and bonus parts separate
- `Die(int)` and `DiceSet(string)` gained an optional random source parameter: source code compiles unchanged, but apps compiled against 1.x must be recompiled

### Added
- `IRandomSource` with `CryptoRandomSource` (the default) and `SeededRandomSource` (the same seed replays the same rolls); `Die`, the standard dice and `DiceSet` accept an optional random source
- `DiceSet.Parse` and `DiceSet.TryParse`; uppercase `"D"` and spaces (such as `" 2D6 + 3 "`) are accepted
- Read-only properties `Die.Sides`, `Bonus.Value`, `DiceSet.Count`, `DiceSet.Sides` and `DiceSet.Bonus`
- `DiceSetTray` is an `IRollable` itself: trays can be nested (a tray cannot contain itself, directly or through another tray), passed to a modifier, and have a `Label` (default `"Tray"`)
- The package ships its XML documentation file, so IntelliSense shows the description of every public member, and a symbols package (`.snupkg`) for debugging

### Removed
- `ExampleAdvantageModifier`: it was a sample, not an API; an advantage modifier example is in the README

### Changed
- Package metadata cleaned up: no more license-acceptance prompt on install, clearer authors, description and tags
- Tests moved to xUnit v3 on Microsoft.Testing.Platform; the 1.7-billion-roll distribution test is replaced by chi-square tests that run in seconds
- Code brought to standard .NET naming and style conventions, enforced at build time
- GitHub Actions: a CI workflow builds and tests every push and pull request, and a release workflow publishes the package to NuGet (Trusted Publishing) when a version change is merged into master, creates the GitHub Release and unlists older versions except 1.2.2

## Version 1.2.2
- Fixed `DiceSetTray`: items are now stored in the tray itself, so `Count`, `foreach`, indexers and LINQ see them, and items added through a `List<IRollable>` reference are rolled too
- `DiceSetTray(List<IRollable>)` now copies the list, so later changes to the caller's list no longer change the tray
- Added tests for `DiceSetTray` and a regression test for repeated `DiceSet` rolls
- README: fixed the dice tray example (missing parenthesis) and the License link

## Version 1.2.1
- Fixed `DiceSet.RollSeparate` (and `Roll`) returning results that grew on every call on the same `DiceSet`
- Definitions with no number of sides after `d` (such as `"d"`, `"d+"`, `"d-"`) now throw `ArgumentException`

## Version 1.2.0
- Added a modifier example implementing IModifier to illustrate a possible use of the interface
- Fixed documentation issues

## Version 1.1.2
- Added dice from the standard set (d4, d6, d8, d10, d12, d20, d100)
- Added IModifier interface left for the use to implement it for creating game specific modifiers in a clean way
- Better examples in README file

## Version 1.1.1
- Bonuses can have negative values representing penalties
- Added two DiceSetTray methods
	- Add, for adding a single IRollable item to the tray
	- AddRange, for adding a list of IRollable items to the tray

## Version 1.1.0
- Added DiceSetTray feature that can:
	- contain multiple DiceSet with different kind of dice and bonuses
	- contain different additional dice
	- contain different bonuses
	- roll the tray together
	- roll dice and bonuses separately
	- roll every DiceSet, additional Dice, and bonuses separately

## Version 1.0.1
- Code documentation and minor revisions

## Version 1.0.0
### Initial release with core functionalities
- Create a custom die of any number of sides (positive integer >= 1) that can be rolled, powered by a cryptographic random number generator that ensures pretty good randomness but also a fair distribution of results (tolerance within 0.25 percent above or below the average in 100M instances)
- Create a set of uniform dice with the possibility of adding a bonus to the roll ("2d4+2" indicates a two 4 sided dice set with an added bonus of 2). The result can be returned as a single number or as a struct with the base result of the dice and the bonus as separated scores

