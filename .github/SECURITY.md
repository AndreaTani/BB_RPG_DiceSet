# Security Policy

## Supported versions

| Version | Supported |
| ------- | --------- |
| 2.0.x   | Yes |
| 1.2.2   | Critical fixes only (for apps that cannot move to .NET 10 yet) |
| Older   | No (these versions are deprecated on NuGet) |

## Reporting a vulnerability

Please **do not open a public issue** for a security problem.

Report it privately with GitHub's private vulnerability reporting:
open the [Security tab](https://github.com/AndreaTani/BB_RPG_DiceSet/security) of this repository
and choose **Report a vulnerability**. Only the maintainer can see the report.

Include, if you can:

- the package version and .NET version you use;
- a short code sample that shows the problem;
- what an attacker could achieve with it.

You should get a first answer within 7 days. Once a fix is published on NuGet,
the advisory is made public and you are credited, unless you prefer not to be.

## Randomness

By default the dice use `CryptoRandomSource`, a cryptographically secure random number generator,
so rolls cannot be predicted. `SeededRandomSource` is meant for replays and tests: the same seed
gives the same rolls, so never use it where a player must not be able to predict the result.
A predictable seeded roll is expected behavior, not a vulnerability.
