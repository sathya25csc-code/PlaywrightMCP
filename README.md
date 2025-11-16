# MCPPlaywright (Repository Root)

This repository contains Playwright-based automation for DemandStream. The C# NUnit BDD project has been moved into `src/demandstream-automation`.

Summary of changes
- The original `ds-automation` folder was backed up and removed.
- A copy now lives at `src/demandstream-automation` and is referenced by the solution (`MCPPlaywright.sln`).
- A backup of the original folder is kept at `backup/` (timestamped).

Quick references
- Project path: `src/demandstream-automation/demandstream-automation.csproj`
- Test results: `src/demandstream-automation/TestResults`
- Solution file: `MCPPlaywright.sln`
- Backup location (example): `backup/ds-automation-20251116-195520`

Build & test (PowerShell)
```powershell
# Build the solution
dotnet build "d:\MCPPlaywright\MCPPlaywright.sln" -c Debug

# Run tests for the demandstream project
dotnet test "d:\MCPPlaywright\src\demandstream-automation\demandstream-automation.csproj" -c Debug --logger "trx;LogFileName=TestResults.trx" --results-directory "d:\MCPPlaywright\src\demandstream-automation\TestResults"
```

Playwright browsers
```powershell
# If you need Playwright browsers (Node.js environment required)
cd src/demandstream-automation
npx playwright install --with-deps
```

Notes & next steps
- The solution file was updated to reference the copied project. A `.sln` backup was created alongside the original: `MCPPlaywright.sln.bak.<timestamp>`.
- A backup of the original `ds-automation` folder was created under `backup/` before removal. Do not delete the backup until you are certain everything is correct.
- Warnings observed during build/test:
  - `System.Text.Json` 8.0.0 has a known advisory (consider updating packages).
  - Some code warnings exist (unused fields in `Pages/DispatchBoardPage.cs`) — consider a small cleanup pass.

Rolling back
- To restore the original project, copy the backup folder back to `ds-automation` and update the solution (or restore the `MCPPlaywright.sln.bak.<timestamp>` file):
```powershell
Copy-Item -Path "d:\MCPPlaywright\backup\ds-automation-20251116-195520\ds-automation" -Destination "d:\MCPPlaywright\ds-automation" -Recurse
Move-Item -Path "d:\MCPPlaywright\MCPPlaywright.sln.bak.<timestamp>" -Destination "d:\MCPPlaywright\MCPPlaywright.sln" -Force
```

Documentation & maintainers
- The full project README and documentation for the demandstream automation project remain in `src/demandstream-automation/README.md`.
- If you'd like, I can open a PR that updates `.github/workflows/automation-tests.yml` and other scripts to the new `src` path and add a short migration note to `PROJECT_OVERVIEW.md`.

If you want me to update CI workflows or generate a PR-style patch for those changes, tell me which files to modify and I'll prepare the patch.
