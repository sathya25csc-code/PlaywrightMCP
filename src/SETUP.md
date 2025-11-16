# Setup Guide for MCP Playwright C# NUnit BDD Automation

This guide walks through the complete setup process for running the DemandStream automation suite locally and in CI/CD.

## Prerequisites Checklist

- [ ] **.NET 8.0 SDK** installed (`dotnet --version`)
- [ ] **Node.js 16+** installed (`node --version`)
- [ ] **Git** installed (`git --version`)
- [ ] **PowerShell 5.1+** or **Bash** available
- [ ] Access to **GitHub repository secrets** (for CI/CD setup)

## Step 1: Clone and Initial Setup

```bash
# Clone the repository
git clone https://github.com/your-org/demandstream-automation.git
cd demandstream-automation

# Restore NuGet packages
dotnet restore

# List packages to verify
dotnet package search Reqnroll
```

## Step 2: Initialize Playwright

```bash
# Install Playwright browsers globally (one time)
npx playwright install --with-deps

# Verify installation
npx playwright install --list
```

**Platform-specific notes:**

- **Windows:** Runs `choco install -y chromium firefox webkit` via Chocolatey
- **macOS:** Uses Homebrew to install system dependencies
- **Linux:** Installs required libraries (libgconf, libatk, etc.)

## Step 3: Configure Credentials (Local Development)

### Option A: User-Secrets (Recommended for Local Dev)

Initialize user-secrets (run once per machine):

```bash
dotnet user-secrets init
```

This creates a `secrets.json` file in `%APPDATA%\Microsoft\UserSecrets\demandstream-automation-secrets\` (Windows) or `~/.microsoft/usersecrets/demandstream-automation-secrets/` (Linux/macOS).

Set your credentials:

```bash
# Set username
dotnet user-secrets set "MCP_USERNAME" "your-test-username@demandstream.com"

# Set password
dotnet user-secrets set "MCP_PASSWORD" "your-test-password"

# List secrets (to verify)
dotnet user-secrets list
```

### Option B: Environment Variables

**PowerShell (temporary for current session):**

```powershell
$env:MCP_USERNAME = "your-username"
$env:MCP_PASSWORD = "your-password"
```

**PowerShell (permanent):**

```powershell
[System.Environment]::SetEnvironmentVariable("MCP_USERNAME", "your-username", "User")
[System.Environment]::SetEnvironmentVariable("MCP_PASSWORD", "your-password", "User")

# Then restart PowerShell to pick up changes
```

**Bash (temporary):**

```bash
export MCP_USERNAME="your-username"
export MCP_PASSWORD="your-password"
```

**Bash (permanent, add to ~/.bashrc or ~/.zshrc):**

```bash
echo 'export MCP_USERNAME="your-username"' >> ~/.bashrc
echo 'export MCP_PASSWORD="your-password"' >> ~/.bashrc
source ~/.bashrc
```

### Option C: testdata.json (Demo/CI Only)

Edit `testdata.json` and add valid test credentials:

```json
{
  "Users": [
    {
      "Id": "user1",
      "Username": "your-actual-username@demandstream.com",
      "Password": "your-actual-password",
      "IsValid": true
    }
  ]
}
```

**⚠️ WARNING:** Never commit real credentials to the repository!

## Step 4: Verify Configuration

Test that the configuration is loaded correctly:

```bash
# Build the project
dotnet build

# Run a simple test
dotnet test --filter "Category=Authentication" --verbosity detailed
```

If successful, you should see:
- Browser launching (if not headless)
- Pages loading
- Test results displayed

## Step 5: Run Tests Locally

### Run All Tests

```bash
dotnet test
```

### Run Specific Feature

```bash
dotnet test --filter "Category=Authentication"
```

### Run with Verbose Output

```bash
dotnet test --verbosity detailed
```

### Run and Generate Reports

```bash
dotnet test \
  --logger "trx;LogFileName=TestResults.trx" \
  --results-directory ./TestResults
```

**Output files:**
- `TestResults/TestResults.trx` – NUnit TRX XML report
- `TestResults/extent-report.html` – ExtentReports HTML report
- `TestResults/*.png` – Screenshots (failures only)

## Step 6: View Test Reports

### ExtentReports HTML Report

```bash
# Open in default browser (Windows)
start TestResults/extent-report.html

# Open in default browser (macOS)
open TestResults/extent-report.html

# Open in default browser (Linux)
xdg-open TestResults/extent-report.html
```

### TRX Report in Visual Studio

1. Open `TestResults/TestResults.trx` in Visual Studio
2. View test results, logs, and error details

## CI/CD Setup: GitHub Actions

### Step 1: Add Repository Secrets

1. Go to **GitHub repository → Settings → Secrets and variables → Actions**
2. Click **New repository secret**
3. Add the following secrets:

| Secret Name | Value |
|-------------|-------|
| `MCP_USERNAME` | Your test account username |
| `MCP_PASSWORD` | Your test account password |

### Step 2: Verify Workflow

The workflow file `.github/workflows/automation-tests.yml` should already be in place. Verify:

```bash
cat .github/workflows/automation-tests.yml | grep -E "MCP_USERNAME|MCP_PASSWORD"
```

Should output:
```
MCP_USERNAME: ${{ secrets.MCP_USERNAME }}
MCP_PASSWORD: ${{ secrets.MCP_PASSWORD }}
```

### Step 3: Trigger a Workflow Run

Push a change to trigger the workflow:

```bash
git add .
git commit -m "Test CI/CD workflow"
git push origin main
```

Go to **GitHub → Actions** tab to monitor the run.

## Troubleshooting

### Issue: "Playwright browsers not installed"

```bash
npx playwright install --with-deps
```

### Issue: "Credentials not found" or "InvalidOperationException"

1. Check environment variables:
   ```powershell
   # PowerShell
   echo $env:MCP_USERNAME
   echo $env:MCP_PASSWORD
   ```

2. Check user-secrets:
   ```bash
   dotnet user-secrets list
   ```

3. If empty, re-run Step 3 above

### Issue: "Selector not found"

1. Verify selectors in `appsettings.json` match the actual website DOM
2. Add debugging by setting `Headless: false` in `appsettings.json`:
   ```json
   "Browser": {
     "Headless": false
   }
   ```
3. Take screenshots to debug:
   ```bash
   dotnet test --verbosity detailed
   ```
   Check `TestResults/*.png` for screenshots

### Issue: Tests timeout

1. Increase timeout in `appsettings.json`:
   ```json
   "Timeout": 60000
   ```

2. Check application response time:
   ```bash
   curl -I http://demandstream.firestreamonline.com/
   ```

### Issue: ".NET SDK not found"

```bash
# Download and install .NET 8.0 SDK
# Windows: https://dotnet.microsoft.com/download
# Or use a package manager:

# Chocolatey (Windows)
choco install dotnet-sdk

# Homebrew (macOS)
brew install dotnet-sdk

# apt (Ubuntu/Debian)
apt-get install dotnet-sdk-8.0
```

## Advanced Configuration

### Custom Browser Configuration

Edit `appsettings.json` to customize browser behavior:

```json
{
  "Application": {
    "Browser": {
      "BrowserType": "firefox",    # chromium, firefox, webkit
      "Headless": false,            # Set to false for debugging
      "SlowMo": 500,                # Slow down actions by 500ms
      "Timeout": 60000,             # Increase timeout to 60 seconds
      "WaitForNavigation": "load"   # networkidle, domcontentloaded, load
    }
  }
}
```

### Parallel Test Execution

Run tests in parallel (by default, NUnit runs with multiple workers):

```bash
dotnet test -- NUnit.NumberOfTestWorkers=4
```

To disable parallelization:

```bash
dotnet test -- NUnit.NumberOfTestWorkers=1
```

### Code Coverage

Generate code coverage reports:

```bash
# Install coverage tool
dotnet tool install --global dotnet-reportgenerator-globaltool

# Run tests with coverage
dotnet test /p:CollectCoverage=true /p:CoverageFormat=cobertura /p:Exclude="[*]DemandStream.Automation.Tests.*"

# Generate HTML coverage report
reportgenerator -reports:coverage.cobertura.xml -targetdir:CoverageReport -reporttypes:Html
```

## Next Steps

1. ✅ Complete setup per this guide
2. 📖 Read `README.md` for feature usage
3. 🧪 Write custom feature files in `Features/`
4. 👥 Add more page objects in `Pages/`
5. 🔄 Add CI/CD triggers and notifications
6. 📊 Set up reporting dashboards (optional)

## Support

For issues or questions:

1. Check troubleshooting section above
2. Review logs in `TestResults/`
3. Enable detailed output: `dotnet test --verbosity detailed`
4. Open an issue on GitHub with error details

---

**Last Updated:** November 2025
