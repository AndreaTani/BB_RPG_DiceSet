# Version history

## Version 2.0.0 (in progress)
- **Breaking:** the package now targets .NET 10 (`net10.0`) only. Apps on .NET 6, 8 or 9 should stay on 1.2.2
- The package now ships its XML documentation file, so IntelliSense shows the descriptions of every public member, and a symbols package (`.snupkg`) for debugging
- Package metadata cleaned up: no more license-acceptance prompt on install, clearer authors, description and tags
- Tests moved to xUnit v3 on Microsoft.Testing.Platform, and the 1.7-billion-roll distribution test replaced by chi-square tests that run in seconds
- Added a GitHub Actions CI workflow that builds and tests every push and pull request
- Code brought to standard .NET naming and style conventions, enforced at build time
- Added IRandomSource with CryptoRandomSource (default) and SeededRandomSource; Die, standard dice and DiceSet accept an optional random source
- **Breaking:** `DiceResult` is now a `readonly record struct`: `Base`, `Bonus` and `Total` are read-only, results with the same parts are equal, and you create one with `new DiceResult(base, bonus)`
- **Breaking:** the `Label` property replaces `GetLabel()` and `SetLabel()` on `IRollable`, `Die`, `Bonus` and `DiceSet`
- **Breaking:** `Min` and `Max` are now properties instead of methods on `IRollable`, `Die`, `Bonus`, `DiceSet` and `DiceSetTray`
- New read-only properties: `Die.Sides`, `Bonus.Value`, and `DiceSet.Count`, `DiceSet.Sides` and `DiceSet.Bonus`
- **Breaking:** `ToString()` returns dice notation: `"d20"` for a `Die`, `"+2"`/`"-3"`/`"+0"` for a `Bonus`, and the normalized notation for a `DiceSet` (`"d20"` gives `"1d20"`, `"2d6+0"` gives `"2d6"`)
- **Breaking:** dice notation parsing is now strict: the whole string must be valid (input like `"3d6x"` or `"hello d20 world"` is rejected), and `"0d6"`, `"d0"` and numbers too large for an `int` throw `ArgumentException` with an explanation
- Added `DiceSet.Parse` and `DiceSet.TryParse`; uppercase `"D"` and spaces (such as `" 2D6 + 3 "`) are accepted
- **Breaking:** `DiceSetTray` no longer inherits `List<IRollable>`; it is a sealed class implementing `IRollable` and `IReadOnlyList<IRollable>`. `Add`, `AddRange`, `Remove`, `Clear`, `Count` and the indexer remain; the other `List` methods are gone
- **Breaking:** the `DiceSetTray(IRollable)` and `DiceSetTray(List<IRollable>)` constructors are replaced by `DiceSetTray(IEnumerable<IRollable>)` and collection initializers (`new DiceSetTray { new D6(), new Bonus(2) }`); `AddRange` takes an `IEnumerable<IRollable>`
- **Breaking:** `DiceSetTray.RollTray()` returns `IReadOnlyList<DiceResult>`
- Trays can be nested (a tray cannot contain itself, directly or through another tray), and have a `Label` (default `"Tray"`) and a `ToString()` such as `"[d6, 3d10-4, +15]"`
- **Breaking:** `IModifier.Modify` now returns `DiceResult` instead of `int`, so modifiers keep the dice and bonus parts separate
- **Breaking:** removed `ExampleAdvantageModifier` from the package (an advantage example will be in the README)
- Added a release workflow: merging a version change into master publishes the package to NuGet (Trusted Publishing), creates the GitHub Release and unlists older versions except 1.2.2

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

