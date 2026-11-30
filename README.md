# BB_RPG_DiceSet

[![CI](https://github.com/AndreaTani/BB_RPG_DiceSet/actions/workflows/ci.yml/badge.svg)](https://github.com/AndreaTani/BB_RPG_DiceSet/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/BB_RPG_DiceSet.svg)](https://www.nuget.org/packages/BB_RPG_DiceSet)
[![Try it online](https://img.shields.io/badge/try%20it-online-7a2e2e)](https://andreatani.github.io/BB_RPG_DiceSet/)
[![Write code online](https://img.shields.io/badge/write%20code-.NET%20Fiddle-512bd4)](https://dotnetfiddle.net/JENYtD)

## Table of Contents

- [Introduction](#introduction)
- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Versions](#versions)
- [Usage](#usage)
  - [Standard and custom dice](#standard-and-custom-dice)
  - [Dice sets and dice notation](#dice-sets-and-dice-notation)
  - [Bonuses and penalties](#bonuses-and-penalties)
  - [Roll results](#roll-results)
  - [Labels, minimum, maximum and notation](#labels-minimum-maximum-and-notation)
  - [Dice trays](#dice-trays)
  - [Repeatable rolls with a seed](#repeatable-rolls-with-a-seed)
  - [Modifiers: an advantage example](#modifiers-an-advantage-example)
- [Randomness and fairness](#randomness-and-fairness)
- [Migrating from 1.x to 2.0](#migrating-from-1x-to-20)
- [Contributing](#contributing)
- [License](#license)

## Introduction

BB_RPG_DiceSet empowers you to integrate comprehensive dice-rolling mechanics into your tabletop RPG (TTRPG) development projects. It offers a user-friendly and versatile C# library for rolling various dice types, applying modifiers, and combining rolls for dynamic gameplay experiences.

By default the dice are rolled with a cryptographically secure random number generator, so rolls are fair and cannot be predicted; you can also plug in a seeded source to replay the same rolls.

**[Try it online](https://andreatani.github.io/BB_RPG_DiceSet/)**: roll dice notation, replay rolls with a seed and build a dice tray in your browser, with nothing to install. The page runs this library compiled to WebAssembly.
To write your own C# against the library before installing it, open the **[.NET Fiddle playground](https://dotnetfiddle.net/JENYtD)** (.NET 10 with the BB_RPG_DiceSet package already added), edit the code and press Run.

## Features

- Standard dice types: roll any of the commonly used dice, d4, d6, d8, d10, d12, d20 and d100.
- Custom dice types: create dice with any number of sides with the `Die` class, like a d32 or a d7 for special game mechanics.
- Dice sets with dice notation: write `"3d10+5"` to roll three ten-sided dice and add 5. Parsing is strict, with `Parse` and `TryParse` and clear error messages.
- Bonuses and penalties: fixed values added to a roll, like +2 or -3.
- Separate results: every roll can return the dice part and the bonus part apart, for example to spot a natural 20.
- Dice trays: combine dice, dice sets, bonuses and even other trays, and roll them together or one by one.
- Modifiers: implement `IModifier` for game-specific rules like advantage or disadvantage.
- Pluggable randomness: cryptographic by default, or seeded for replays and tests.
- Every call to `Roll()` performs a new roll.

## Requirements

- .NET 10 or later.
- Apps on .NET 6, 8 or 9 can keep using version 1.2.2.

## Installation

From the command line:

```bash
dotnet add package BB_RPG_DiceSet
```

Or directly from Visual Studio:

1. Right-click on your project in the Solution Explorer.
2. Select "Manage NuGet Packages..."
3. In the search bar, type "BB_RPG_DiceSet".
4. Select the package and click "Install".

## Versions

Here are listed the latest versions with their most prominent changes; see the [Changelog](https://github.com/AndreaTani/BB_RPG_DiceSet/blob/master/CHANGELOG.md) for the full history.

- **Version 2.0.0:** redesigned API for .NET 10 (see [Migrating from 1.x to 2.0](#migrating-from-1x-to-20)) and seedable random sources for repeatable rolls
- **Version 1.2.2:** DiceSetTray works as a normal list (Count, foreach, LINQ); the last version for .NET 6, 8 and 9

## Usage

Create a `Die`, a `DiceSet`, a `Bonus` or a `DiceSetTray`, then call `Roll()` to get the total, or `RollSeparate()` to get the dice part and the bonus part apart. A `DiceSetTray` can also roll each of its items separately with `RollTray()`.

All the examples below use:

```csharp
using BB_RPG_DiceSet;
```

### Standard and custom dice

```csharp
Die d20 = new D20();         // a classic twenty-sided die
int result = d20.Roll();     // 1 to 20
Console.WriteLine($"d20: {result}");

Die d32 = new Die(32);       // a custom die with 32 sides
Console.WriteLine($"d32: {d32.Roll()}");
```

### Dice sets and dice notation

A dice set uses the classic notation `NdS+B`: `N` dice (optional, 1 if missing) with `S` sides, plus an optional bonus `+B` or penalty `-B`. Uppercase `D` and spaces are accepted: `"2D6 + 3"`.

```csharp
// The constructor and Parse do the same thing
var fireball = new DiceSet("8d6");
var attack = DiceSet.Parse("1d20+5");
Console.WriteLine($"Fireball: {fireball.Roll()}, attack: {attack.Roll()}");

// TryParse never throws: use it for input typed by a user
if (DiceSet.TryParse("3d10-4", out DiceSet? damage))
{
    Console.WriteLine($"Damage: {damage.Roll()}");
}

// Invalid notation throws an ArgumentException that says why
try
{
    DiceSet.Parse("0d6");
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
    // The number of dice in '0d6' must be at least 1. (Parameter 'notation')
}
```

The whole string must be valid notation: `"3d6x"` or `"hello d20 world"` are rejected, and so are `"0d6"`, `"d0"` and numbers too large for an `int`.

### Bonuses and penalties

```csharp
var strength = new Bonus(3);   // always rolls 3
var curse = new Bonus(-2);     // a penalty, always rolls -2
Console.WriteLine($"{strength.Roll()} and {curse.Roll()}");
```

### Roll results

`RollSeparate()` returns a `DiceResult` with the dice part (`Base`), the bonus part (`Bonus`) and their sum (`Total`). Results with the same parts are equal, and a result can be deconstructed.

```csharp
DiceResult result = new DiceSet("1d20+5").RollSeparate();
Console.WriteLine($"Dice: {result.Base}, bonus: {result.Bonus}, total: {result.Total}");

if (result.Base == 20)
{
    Console.WriteLine("Natural 20!");
}

var (dice, bonus) = result;  // deconstruction
Console.WriteLine($"{dice} + {bonus}");
```

### Labels, minimum, maximum and notation

Every rollable item has a `Label` you can change, and `Min` and `Max` properties with the lowest and highest possible roll. `ToString()` returns the dice notation.

```csharp
var damage = new DiceSet("2d6+3") { Label = "Sword damage" };
Console.WriteLine($"{damage.Label}: {damage.Min} to {damage.Max}");  // Sword damage: 5 to 15

Console.WriteLine(new D20().ToString());           // d20
Console.WriteLine(new DiceSet("d20").ToString());  // 1d20
Console.WriteLine(new Bonus(-3).ToString());       // -3
Console.WriteLine($"{damage.Count} dice with {damage.Sides} sides, bonus {damage.Bonus}");
```

### Dice trays

A `DiceSetTray` groups dice, dice sets, bonuses and other trays, and is itself rollable.

```csharp
// For example a special damage with several dice types and a bonus
var tray = new DiceSetTray
{
    new D6(),
    new DiceSet("3d10-4"),
    new Bonus(15),
};

// Roll the entire tray for a total number
Console.WriteLine($"Tray: {tray}, result: {tray.Roll()}");  // Tray: [d6, 3d10-4, +15], result: ...

// Roll the tray for the dice result and the bonus result separately
DiceResult separate = tray.RollSeparate();
Console.WriteLine($"Base = {separate.Base}, Bonus = {separate.Bonus}");

// Roll every item in the tray and get one result per item, in order
foreach (DiceResult item in tray.RollTray())
{
    Console.WriteLine($"Item: Base = {item.Base}, Bonus = {item.Bonus}");
}

// Trays can be nested, and LINQ works over the items
var fullAttack = new DiceSetTray { new D20(), tray };
Console.WriteLine($"{fullAttack} from {fullAttack.Min} to {fullAttack.Max}");
Console.WriteLine($"Dice in the tray: {tray.OfType<Die>().Count()}");
```

### Repeatable rolls with a seed

`Die`, the standard dice and `DiceSet` take an optional `IRandomSource`. The default is `CryptoRandomSource`; a `SeededRandomSource` gives the same rolls every time for the same seed, which is useful to replay a game session or to write tests. You can also implement `IRandomSource` yourself.

```csharp
var first = new DiceSet("4d6", new SeededRandomSource(42));
var second = new DiceSet("4d6", new SeededRandomSource(42));

Console.WriteLine(first.Roll() == second.Roll());  // True: same seed, same rolls
```

A `SeededRandomSource` is not thread-safe (use one per thread or game session) and its rolls can be predicted from the seed, so don't use it where fairness against cheating matters.

### Modifiers: an advantage example

Implement `IModifier` to create game-specific rules. `Modify` returns a `DiceResult`, so the dice part and the bonus part stay separate. This example rolls twice and keeps the higher total, as in the "advantage" rule of many games:

```csharp
public sealed class AdvantageModifier : IModifier
{
    public DiceResult Modify(IRollable rollable)
    {
        ArgumentNullException.ThrowIfNull(rollable);

        DiceResult first = rollable.RollSeparate();
        DiceResult second = rollable.RollSeparate();

        return second.Total > first.Total ? second : first;  // on a tie, keep the first
    }
}
```

```csharp
DiceResult attack = new AdvantageModifier().Modify(new DiceSet("1d20+5"));
Console.WriteLine($"Attack with advantage: {attack.Total} (natural {attack.Base})");
```

It works with any `IRollable`: a die, a dice set, a bonus or a whole tray.

## Randomness and fairness

By default every roll uses .NET's cryptographically secure random number generator (`RandomNumberGenerator`). The fairness of every standard die (d4, d6, d8, d10, d12, d20 and d100) is checked by a chi-square goodness-of-fit test that rolls 1,000 times per face and fails if the distribution is not uniform at a significance level of 0.001. These tests run in CI on every push.

## Migrating from 1.x to 2.0

Version 2.0 targets .NET 10 and modernizes the API. Each breaking change, with the 1.x code and the 2.0 code:

**Target framework.** The package targets `net10.0` only. Move your app to .NET 10, or stay on 1.2.2 for .NET 6, 8 or 9.

**Labels.** `GetLabel()` and `SetLabel()` are replaced by the `Label` property.

```csharp
// 1.x
die.SetLabel("Attack");
string label = die.GetLabel();

// 2.0
die.Label = "Attack";
string label = die.Label;
```

**Minimum and maximum.** `Min()` and `Max()` are properties.

```csharp
// 1.x
int range = diceSet.Max() - diceSet.Min();

// 2.0
int range = diceSet.Max - diceSet.Min;
```

**DiceResult.** It is a `readonly record struct`: create it with its constructor, its parts are read-only, and results with the same parts are equal.

```csharp
// 1.x
var result = new DiceResult { Base = 7, Bonus = 3 };
result.Bonus += 1;

// 2.0
var result = new DiceResult(7, 3);
result = result with { Bonus = result.Bonus + 1 };
```

**Strict dice notation.** The whole string must be valid notation. Input that 1.x silently accepted, such as `"3d6x"` (read as 3d6) or `"hello d20 world"` (read as d20), now throws an `ArgumentException`, as do `"0d6"` and `"d0"`. Use `TryParse` for input you don't control.

```csharp
// 1.x
var dice = new DiceSet(userInput);  // accepted almost anything containing "d" and a number

// 2.0
if (!DiceSet.TryParse(userInput, out DiceSet? dice))
{
    Console.WriteLine($"'{userInput}' is not valid dice notation");
}
```

**DiceSetTray.** The tray no longer inherits `List<IRollable>`: `Add`, `AddRange`, `Remove`, `Clear`, `Count`, the indexer, `foreach` and LINQ still work, the other `List` methods are gone. The single-item and `List` constructors are replaced by a collection constructor and collection initializers, and `RollTray()` returns an `IReadOnlyList<DiceResult>`. Because `Min` and `Max` are tray properties, use `tray.Select(i => i.Max).Max()` instead of LINQ's `tray.Max(i => i.Max)`.

```csharp
// 1.x
var tray = new DiceSetTray(new Die(6));
tray.AddRange(new List<IRollable> { new Bonus(2) });
List<DiceResult> results = tray.RollTray();
List<IRollable> items = tray;

// 2.0
var tray = new DiceSetTray { new Die(6), new Bonus(2) };
IReadOnlyList<DiceResult> results = tray.RollTray();
IReadOnlyList<IRollable> items = tray;
```

**IModifier.** `Modify` returns a `DiceResult` instead of an `int`.

```csharp
// 1.x
public int Modify(IRollable rollableObject) => Math.Max(rollableObject.Roll(), rollableObject.Roll());

// 2.0
public DiceResult Modify(IRollable rollable)
{
    DiceResult first = rollable.RollSeparate();
    DiceResult second = rollable.RollSeparate();
    return second.Total > first.Total ? second : first;
}
```

**ExampleAdvantageModifier.** It was a sample, so it is no longer in the package. Copy the [advantage example](#modifiers-an-advantage-example) into your project if you used it.

**Optional random source.** `Die(int)` and `DiceSet(string)` became `Die(int, IRandomSource? random = null)` and `DiceSet(string, IRandomSource? random = null)`. Your source code compiles unchanged, but apps or libraries compiled against 1.x must be recompiled against 2.0.

**ToString.** `Die`, `Bonus`, `DiceSet` and `DiceSetTray` now return dice notation, such as `"d20"`, `"+2"`, `"2d6+3"` and `"[d6, +2]"`, instead of the type name.

## Contributing

Feel free to contribute to the development of BB_RPG_DiceSet.
If you encounter any issues or have suggestions for improvement, please [open an issue](https://github.com/AndreaTani/BB_RPG_DiceSet/issues/new/choose) or submit a pull request.
Read the [contributing guide](https://github.com/AndreaTani/BB_RPG_DiceSet/blob/master/.github/CONTRIBUTING.md) for how to build, test and propose changes; everyone taking part follows the [Code of Conduct](https://github.com/AndreaTani/BB_RPG_DiceSet/blob/master/.github/CODE_OF_CONDUCT.md).
To report a security problem privately, see the [security policy](https://github.com/AndreaTani/BB_RPG_DiceSet/blob/master/.github/SECURITY.md).

The online demo is the Blazor WebAssembly app in `BB_RPG_DiceSet.Demo`. Run it locally with `dotnet run --project BB_RPG_DiceSet.Demo`; a push to `master` that changes the demo or the library publishes it to GitHub Pages.

## License

BB_RPG_DiceSet is licensed under the [MIT License](https://github.com/AndreaTani/BB_RPG_DiceSet/blob/master/LICENSE.txt).
