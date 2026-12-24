# AGENTS.md

Development happens only through Victor and Cursor agents.

## What this repo is

EODHDLibrary is an EODHD library: a .NET 10 (`net10.0`) C# client for the EODHD REST API.

The public surface is `EodhdClient`, `EodhdClientOptions`, `Result<T>`, plus types in `EODHDLibrary.Enums`, `EODHDLibrary.Models`, and `EODHDLibrary.Helpers`. The client exposes 32 typed methods and 32 `*AsJsonAsync` methods. The library has no NuGet dependencies.

## Build, run, and test

```bash
dotnet build -c Debug
dotnet build -c Release
dotnet test
```

`dotnet test` excludes the opt-in live smoke test (`[Trait("Category", "Live")]`). There is no separate run target; this is a class library.

SDK: `global.json` pins `10.0.400` with `rollForward` `latestFeature`.

## Layout

| Path | What it is |
|---|---|
| `EODHDLibrary.sln` | Solution. |
| `src/EODHDLibrary/EODHDLibrary.csproj` | Library project (`net10.0`, assembly/root namespace `EODHDLibrary`). |
| `tests/EODHDLibrary.Tests/EODHDLibrary.Tests.csproj` | xUnit tests. |
| `Directory.Build.props` | Shared `Nullable`, `TreatWarningsAsErrors`, and target framework. |
| `global.json` | SDK pin. |
| `LICENSE` | MIT License. |
| `README.md` | Short description of the repository. |
| `AGENTS.md` | This file. |
| `.cursor/rules/coding-standards.mdc` | C# / .NET coding standards. |

## Dependencies on other vdiamond repos

None.

## Conventions

`.cursor/rules/coding-standards.mdc` is the governing standard.

The library project must stay on BCL and `System.Text.Json` only. Do not add NuGet packages to `src/EODHDLibrary`.

## What not to touch

- Secrets and API keys. Do not commit them.
- The public API. Ask Victor before changing it.
- `.grok/` and other agent instruction formats. Agent instructions are this file and `.cursor/rules/`.
