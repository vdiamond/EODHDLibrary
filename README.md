# EODHDLibrary

.NET 10 (`net10.0`) class library for the [EODHD](https://eodhd.com) REST API. The assembly and root namespace are `EODHDLibrary`. The library has **no NuGet dependencies**; it uses the BCL and `System.Text.Json` only.

`EodhdClient` exposes 32 typed methods and 32 matching `*AsJsonAsync` methods. Every call returns `Result<T>`. Requests authenticate with `Authorization: Bearer <apiKey>`. Optional `MaxRequestsPerMinute` enables a 60-second sliding-window client-side gate.

## Build and test

```bash
dotnet build -c Debug
dotnet build -c Release
dotnet test
```

`dotnet test` excludes the opt-in live smoke test (`Category=Live`). To run that test, set `EODHD_API_KEY` or use the `demo` key and pass `--filter Category=Live`.

## Layout

| Path | What it is |
|---|---|
| `EODHDLibrary.sln` | Solution. |
| `src/EODHDLibrary/` | Library project. |
| `tests/EODHDLibrary.Tests/` | xUnit tests. |
| `LICENSE` | MIT License. |
| `AGENTS.md` | Guidance for Cursor agents. |

Guidance for Cursor agents is in [AGENTS.md](AGENTS.md).

## License

MIT. See [LICENSE](LICENSE).
