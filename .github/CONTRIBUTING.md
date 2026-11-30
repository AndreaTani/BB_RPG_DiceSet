# Contributing to BB_RPG_DiceSet

Thanks for your interest in the project! Bug reports, ideas and pull requests are all welcome.
By taking part you agree to follow the [Code of Conduct](CODE_OF_CONDUCT.md).

## Reporting bugs and asking for features

- **Bugs**: [open a bug report](https://github.com/AndreaTani/BB_RPG_DiceSet/issues/new?template=bug_report.yml).
  A short code sample that reproduces the problem helps the most; the
  [.NET Fiddle playground](https://dotnetfiddle.net/JENYtD) is an easy way to share one.
- **Features**: [open a feature request](https://github.com/AndreaTani/BB_RPG_DiceSet/issues/new?template=feature_request.yml)
  **before** writing the code, so we can agree on the design first.
  The library keeps to generic dice mechanics; rules of a specific game (such as D&D advantage)
  are better suited to a separate add-on package.
- **Security problems**: do not open an issue, follow the [security policy](SECURITY.md).

## Building and testing

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) (the version is pinned in `global.json`).

```bash
dotnet build
dotnet test --filter-not-trait "Category=Statistical"   # fast unit tests
dotnet test --filter-trait "Category=Statistical"       # chi-square tests on the dice distribution
```

A statistical test can fail by pure chance about once in 1,000 runs: if it fails once, run it again.

The online demo is the Blazor WebAssembly app in `BB_RPG_DiceSet.Demo`.
Run it locally with `dotnet run --project BB_RPG_DiceSet.Demo`.

## Code conventions

- Follow the [.NET coding conventions](https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions);
  the rules are in `.editorconfig` and `Directory.Build.props`.
- The analyzers run during every build and **warnings fail the build**, so build before you push.
- Use file-scoped namespaces and add XML documentation (`///`) to every public member.
- Add or update tests for every change in behavior.

## Pull requests

1. Fork the repository and create a branch from `master` with a meaningful name (for example `AddExplodingDice`).
2. Keep each pull request focused on one change.
3. Add a line to `CHANGELOG.md` under the version being prepared.
4. Do not change `<Version>` in the project file: the maintainer chooses the version number,
   and a version change merged into `master` publishes a new package to NuGet.
5. Minor versions (2.x) must not break existing code: do not remove or rename public members,
   and do not add members to the `IRollable` or `IModifier` interfaces.
6. Make sure the CI checks are green.

## License

By contributing, you agree that your contributions are licensed under the [MIT License](../LICENSE.txt).
