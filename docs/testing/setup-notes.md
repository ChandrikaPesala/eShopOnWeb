1. SDK Version

# Setup Notes
## Prerequisites
The repository's `global.json` specifies the .NET SDK version:

```
{"sdk": {"version": "10.0.0", "rollForward": "latestFeature"}}
```

The solution's `Directory.Packages.props` sets the target framework to `net10.0`.

Manual verification required: confirm the `dotnet` SDK `10.0.0` (or compatible roll-forward) is actually installed on the host machine.

2. Restore Command

Run restore from the repository root. Example commands verified from this repo:

```powershell
dotnet restore eShopOnWeb.slnx
```

or (general):

```powershell
dotnet restore
```

3. Build Command

Build the solution or specific projects. Examples present in the repository and task definitions:

```powershell
dotnet build eShopOnWeb.slnx
# or build the Web project (used by provided tasks)
dotnet build src/Web/Web.csproj
```

The workspace includes a task that runs `dotnet build ${workspaceFolder}/src/Web/Web.csproj`.

4. Test Command

Run tests at solution or per-project level. Verified examples in this repo:

```powershell
# Run all tests in the solution
dotnet test eShopOnWeb.slnx

# Run a specific test project (unit tests)
dotnet test tests/UnitTests/UnitTests.csproj

# Run Playwright end-to-end tests
dotnet test tests/EndToEndTests/EndToEndTests.csproj
```

The `tests/EndToEndTests/README.md` includes the Playwright test run command above.

5. Application Run Steps

The repository provides a `watch` task and guidance for running the Web app. Verified commands and guidance:

```powershell
# Start the Web project with file-watch (from repo root)
dotnet watch run --project src/Web/Web.csproj

# Or run directly
dotnet run --project src/Web/Web.csproj
```

Notes from the repo: Playwright smoke tests start the Web app automatically using its normal launch profile (`https://localhost:5001`). See `tests/EndToEndTests/README.md` for details.

6. Setup Issues / Prerequisites

- .NET SDK: `global.json` specifies `10.0.0`. Verify `dotnet --version` on the host and install/align if necessary.
- Playwright for .NET: the repo includes `Microsoft.Playwright` in central package versions. Playwright browser binaries must be installed before running browser tests. Verified install command from `tests/EndToEndTests/README.md`:

```powershell
# Build the EndToEndTests project to produce the Playwright script
dotnet build tests/EndToEndTests/EndToEndTests.csproj

# Install browser binaries (PowerShell Core / pwsh)
pwsh tests/EndToEndTests/bin/Debug/net10.0/playwright.ps1 install
```

Manual verification required: availability of `pwsh` (PowerShell Core) on the host; if not present, install PowerShell 7+ or run equivalent Playwright install steps.

- Database: the app uses SQL Server / LocalDB by default in `src/Web/appsettings.json` (connection strings reference `(localdb)\\mssqllocaldb`). The repository `README.md` documents EF tool usage and database update commands required to seed databases before first run. Verified commands in `README.md` include:

```powershell
dotnet tool restore
dotnet ef database update -c catalogcontext -p ../Infrastructure/Infrastructure.csproj -s Web.csproj
dotnet ef database update -c appidentitydbcontext -p ../Infrastructure/Infrastructure.csproj -s Web.csproj
```

Manual verification required: a local SQL Server instance or dev container setup, and that `dotnet-ef` is installed (the README includes `dotnet tool update --global dotnet-ef`). Alternatively, the app can be configured to use in-memory databases via configuration — verify `appsettings.json` and the desired runtime settings before running.

- Dev container / Docker option: the repo includes a `.devcontainer` and `docker-compose.yml`; you can use the dev container or Docker Compose instead of local tool installs. Verify Docker / Dev Containers availability if you choose that path.

- Other tools: `dotnet-ef` (EF CLI) and any global tools listed in `README.md` may be needed for database migrations. Verify tool availability with `dotnet tool list -g`.

If any of the above items (SDK installation, Playwright browser binaries, SQL Server availability, `pwsh`, or `dotnet-ef`) cannot be confirmed from this repository, manual verification is required on the target machine to ensure tests and the application can run.
