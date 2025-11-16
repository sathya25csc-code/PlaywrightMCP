# MCP Playwright C# NUnit BDD Automation

A complete end-to-end browser automation solution for **DemandStream** (`http://demandstream.firestreamonline.com/`) using Playwright, Reqnroll (BDD), NUnit, and ExtentReports. Fully integrated with GitHub Actions CI/CD and local test execution.

## 📋 Tech Stack

- **.NET 8.0** – Modern framework with latest language features
- **Microsoft Playwright** – Cross-browser automation API
- **NUnit** – Test runner and assertions framework
- **Reqnroll 2.0** – Cucumber-style BDD (Gherkin) for .NET
- **Reqnroll.NUnit** – NUnit integration for Reqnroll
- **AventStack ExtentReports** – Advanced HTML test reporting
- **Microsoft.Extensions.Configuration** – Configuration management with user-secrets support
- **System.Text.Json** – JSON parsing and handling

## 🏗️ Project Structure

```
demandstream-automation/
├── .github/workflows/
│   └── automation-tests.yml       # GitHub Actions CI/CD workflow
├── Drivers/
│   └── BrowserDriver.cs           # Playwright browser and context management
├── Pages/
│   ├── BasePage.cs                # Base class for all page objects
│   ├── LoginPage.cs               # Login page object model
│   └── DashboardPage.cs           # Dashboard page object model
├── Steps/
│   ├── AuthenticationSteps.cs      # BDD steps for login scenarios
│   ├── CommonSteps.cs             # Reusable common steps
├── Support/
│   ├── ScenarioContext.cs         # Test context and driver lifecycle
│   └── TestBase.cs                # Reqnroll hooks + ExtentReports integration
├── Helpers/
│   ├── ConfigurationHelper.cs     # Load appsettings, user-secrets, env vars
│   └── JsonToBddHelper.cs         # Convert JSON data to BDD tables/dicts
├── Features/
│   ├── Authentication/
│   │   └── Login.feature          # Login scenario examples
│   └── Navigation/
│       └── Dashboard.feature      # Navigation and dashboard scenarios
├── appsettings.json               # Application configuration (no secrets)
├── testdata.json                  # Test data (JSON-driven BDD inputs)
├── demandstream-automation.csproj  # Project file with package references
├── .gitignore                      # Git ignore rules
└── README.md                       # This file
```

## 🚀 Quick Start

### Prerequisites

1. **Windows, macOS, or Linux** with PowerShell or bash
2. **.NET 8.0 or later** – [Download](https://dotnet.microsoft.com/download)
3. **Node.js 16+** – [Download](https://nodejs.org/)
4. **Git** – [Download](https://git-scm.com/)

### 1. Clone and Restore

```bash
git clone https://github.com/your-org/demandstream-automation.git
cd demandstream-automation
dotnet restore
```

### 2. Install Playwright Browsers

Playwright requires system dependencies for Chromium, Firefox, or WebKit:

```bash
npx playwright install --with-deps
```

Or with a specific browser:

```bash
npx playwright install chromium --with-deps
```

### 3. Configure Credentials

Choose one of the following (in order of priority):

#### Option A: Use User-Secrets (Recommended)

Initialize user-secrets (one time):

```bash
dotnet user-secrets init
```

Set credentials:

```bash
dotnet user-secrets set "MCP_USERNAME" "your-username"
dotnet user-secrets set "MCP_PASSWORD" "your-password"
```

#### Option B: Use Environment Variables

**PowerShell:**
```powershell
$env:MCP_USERNAME="your-username"
$env:MCP_PASSWORD="your-password"
```

**Bash:**
```bash
export MCP_USERNAME="your-username"
export MCP_PASSWORD="your-password"
```

#### Option C: Use testdata.json (Demo Only)

Edit `testdata.json` and add users. **Do not commit real credentials** – this is for demo/CI only.

### 4. Run Tests Locally

**All tests:**
```bash
dotnet test
```

**Specific feature:**
```bash
dotnet test --filter "Category=Authentication"
```

**Verbose output:**
```bash
dotnet test --verbosity detailed
```

**Generate TRX report:**
```bash
dotnet test --logger "trx;LogFileName=TestResults.trx" --results-directory ./TestResults
```

### 5. View Test Reports

- **ExtentReports HTML:** Open `TestResults/extent-report.html` in a browser
- **TRX Report:** Open `TestResults/TestResults.trx` in Visual Studio or a TRX viewer
- **Screenshots:** Check `TestResults/*.png` for failure screenshots

## 📝 Configuration Files

### appsettings.json

Application and browser settings (checked into repo):

```json
{
  "Application": {
    "BaseUrl": "http://demandstream.firestreamonline.com/",
    "Browser": {
      "BrowserType": "chromium",
      "Headless": true,
      "SlowMo": 0,
      "Timeout": 30000,
      "WaitForNavigation": "networkidle"
    }
  },
  "Selectors": {
    "LoginPage": {
      "UsernameField": "[name='username']",
      "PasswordField": "[name='password']",
      "LoginButton": "button[type='submit']",
      "ErrorMessage": ".error-message"
    }
  }
}
```

### testdata.json

Test data (users, forms, etc.) – use for JSON-driven BDD:

```json
{
  "Users": [
    {
      "Id": "user1",
      "Username": "testuser@demandstream.com",
      "Password": "TestPassword123!",
      "IsValid": true
    },
    {
      "Id": "invalid_user",
      "Username": "invalid@example.com",
      "Password": "WrongPassword",
      "IsValid": false
    }
  ],
  "FormData": [
    {
      "Id": "form1",
      "FirstName": "John",
      "LastName": "Doe",
      "Email": "john.doe@example.com"
    }
  ]
}
```

## 🧪 BDD Usage

### Scenario with Direct Credentials

```gherkin
Scenario: Login with hardcoded credentials
  Given the user navigates to the login page
  When I login with username "testuser@demandstream.com" and password "TestPassword123!"
  Then the user should be logged in
```

### Scenario with JSON-Driven Data (Recommended)

```gherkin
Scenario: Login with JSON data
  Given the user navigates to the login page
  When I login with JSON data "Users[0]"
  Then the user should be logged in
```

The step definition loads `testdata.json`, retrieves `Users[0]`, and extracts `Username` and `Password`.

### Scenario Outline with Examples

```gherkin
Scenario Outline: Multiple login attempts
  When the user enters username "<username>"
  And the user enters password "<password>"
  And the user clicks the login button
  Then the user should <result>

  Examples:
    | username                  | password          | result                |
    | testuser@demandstream.com | TestPassword123!  | be logged in          |
    | invalid@example.com       | WrongPassword     | see an error message  |
```

## 📦 JSON-Driven BDD Integration

### JsonToBddHelper Usage

The `JsonToBddHelper` class converts JSON test data into formats usable by Reqnroll:

```csharp
// Get a specific user as a dictionary
var userData = helper.GetDataAsDict("Users[0]");
// Returns: { "Username": "testuser@demandstream.com", "Password": "..." }

// Get all users as a list
var users = helper.GetArrayAsDictList("Users");

// Convert array to Reqnroll Table
var table = helper.ConvertArrayToTable("FormData");

// Get a specific value
var username = helper.GetValue("Users[0]", "Username");

// Filter by condition
var validUsers = helper.FilterArray("Users", "IsValid", "true");
```

## 🔒 Credentials & Secrets Management

**Priority order** (highest to lowest):

1. **Environment Variables** – Set `MCP_USERNAME` and `MCP_PASSWORD`
2. **User-Secrets** – Via `dotnet user-secrets set`
3. **testdata.json** – Fallback for demo/CI (use env vars in production)

**Best practices:**

- ✅ Use environment variables in CI/CD
- ✅ Use user-secrets for local development
- ✅ Never commit real credentials to the repo
- ✅ Add `secrets.json` to `.gitignore`

## 🔄 Page Object Model (POM)

### BasePage (Base Class)

```csharp
public abstract class BasePage
{
    protected async Task FillAsync(string selector, string value);
    protected async Task ClickAsync(string selector);
    protected async Task<string?> GetTextAsync(string selector);
    protected async Task WaitForElementAsync(string selector, int timeoutMs);
    protected async Task<bool> IsElementVisibleAsync(string selector);
}
```

### LoginPage (Example)

```csharp
public class LoginPage : BasePage
{
    public async Task LoginAsync(string username, string password);
    public async Task EnterUsernameAsync(string username);
    public async Task EnterPasswordAsync(string password);
    public async Task ClickLoginAsync();
    public async Task<bool> IsErrorMessageDisplayedAsync();
}
```

## 📊 Test Hooks & ExtentReports

### Reqnroll Hooks

- **[BeforeTestRun]** – Initializes ExtentReports (runs once before all tests)
- **[BeforeScenario]** – Sets up browser context (runs before each test)
- **[AfterScenario]** – Captures screenshots on failure, closes context (runs after each test)
- **[AfterTestRun]** – Flushes ExtentReports to disk (runs once after all tests)

### ExtentReports Features

- ✅ HTML report with test status, timestamps, and logs
- ✅ Automatic screenshot capture on failure
- ✅ Test categorization by scenario name
- ✅ System info (browser, OS, base URL, etc.)
- ✅ Dark theme for better readability

**Report location:** `TestResults/extent-report.html`

## 🚀 CI/CD with GitHub Actions

### Setup GitHub Secrets

1. Go to **Settings → Secrets and variables → Actions**
2. Add repository secrets:
   - `MCP_USERNAME` – Your test account username
   - `MCP_PASSWORD` – Your test account password

### Workflow Details

The `.github/workflows/automation-tests.yml` workflow:

1. **Triggers** on `push` and `pull_request` to `main` and `develop`
2. **Runs on** `windows-latest` (for Playwright compatibility)
3. **Steps:**
   - Checkout code
   - Install .NET 8.0
   - Install Node.js 18
   - Install Playwright browsers (`npx playwright install --with-deps`)
   - Restore NuGet packages
   - Build solution
   - Run tests with TRX logging
   - Upload artifacts (TRX, HTML report, screenshots)
   - Publish test results summary

### Artifacts

After each run, the following are uploaded:

- **test-results-trx** – NUnit TRX XML file
- **extent-report** – ExtentReports HTML
- **failure-screenshots** – PNG screenshots of failures

### Running Workflows Locally

Test the workflow locally using [**act**](https://github.com/nektos/act):

```bash
# Install act (one time)
choco install act

# Run the workflow
act -s MCP_USERNAME=testuser -s MCP_PASSWORD=testpass
```

## 🛠️ Building & Debugging

### Build the project:

```bash
dotnet build --configuration Release
```

### Run tests with detailed output:

```bash
dotnet test --configuration Release --verbosity detailed
```

### Run a specific feature:

```bash
dotnet test --filter "Category=Authentication"
```

### Debug in Visual Studio:

1. Open the `.csproj` in Visual Studio
2. Set breakpoints in step definitions
3. Run a test with the debugger (Ctrl+F5)

### Enable browser headless mode off (for debugging):

Edit `appsettings.json`:

```json
{
  "Application": {
    "Browser": {
      "Headless": false
    }
  }
}
```

## 📋 Parallel Test Execution

Tests are configured to run in parallel:

- **Each scenario** gets its own browser context
- **[Parallelizable(ParallelScope.All)]** allows NUnit to run tests concurrently
- **No shared state** between contexts ensures safe parallelization

To adjust parallelization, edit the test configuration or use:

```bash
dotnet test --configuration Release -- NUnit.NumberOfTestWorkers=4
```

## 🔄 Continuous Integration Best Practices

1. **Branch protection rules** – Require all tests to pass before merge
2. **Scheduled runs** – Run tests nightly for baseline stability
3. **Environment parity** – Keep test data and selectors in sync with production
4. **Flakiness tracking** – Re-run failed tests and monitor patterns
5. **Report retention** – Archive reports for compliance/audit

## 📚 Step Definition Reference

### Authentication Steps

| Step | Example |
|------|---------|
| Navigate to login | `Given the user navigates to the login page` |
| Login (hardcoded) | `When I login with username "user@test.com" and password "pass123"` |
| Login (JSON data) | `When I login with JSON data "Users[0]"` |
| Enter username | `When the user enters username "testuser"` |
| Enter password | `When the user enters password "testpass"` |
| Click login | `When the user clicks the login button` |
| Verify login | `Then the user should be logged in` |
| Verify error | `Then the user should see an error message` |
| Verify error text | `Then the error message should contain "Invalid"` |

### Common Steps

| Step | Example |
|------|---------|
| Wait | `When the user waits for 2 seconds` |
| Navigate to URL | `When the user navigates to "http://example.com"` |
| Verify URL | `Then the user should be on "example.com"` |
| Verify page title | `Then the page title should be "Dashboard"` |

## 🐛 Troubleshooting

### Issue: "Playwright browsers not installed"

**Solution:**
```bash
npx playwright install --with-deps
```

### Issue: "Selector not found" or "Element not visible"

**Solution:**
1. Verify the selector in `appsettings.json` matches the actual DOM
2. Check that the application is loaded (add `waitForNavigation` step)
3. Take a screenshot on failure to debug

### Issue: "Credentials not found"

**Solution:**
1. Ensure environment variable or user-secret is set:
   ```bash
   # Check env var
   echo $env:MCP_USERNAME
   # Or check user-secret
   dotnet user-secrets list
   ```
2. Verify `testdata.json` has fallback data (for demo)

### Issue: Tests timeout

**Solution:**
1. Increase timeout in `appsettings.json`:
   ```json
   "Timeout": 60000
   ```
2. Check application response time
3. Review network conditions and add explicit waits

### Issue: Flaky tests

**Solution:**
1. Use explicit waits (`waitForSelector`, `waitForNavigation`)
2. Increase `SlowMo` in browser config for debugging
3. Avoid `Thread.Sleep()` – use Playwright waits instead
4. Ensure test data is clean and consistent

## 📖 Additional Resources

- [Playwright .NET Documentation](https://playwright.dev/dotnet/)
- [Reqnroll Documentation](https://docs.reqnroll.net/)
- [NUnit Documentation](https://docs.nunit.org/)
- [ExtentReports 5.0 Documentation](https://www.extentreports.com/docs/v5/csharp/)
- [Gherkin Syntax Guide](https://cucumber.io/docs/gherkin/)

## 📝 License

This project is licensed under the MIT License – see `LICENSE` file for details.

## 🤝 Contributing

1. Create a feature branch (`git checkout -b feature/my-feature`)
2. Commit changes (`git commit -am 'Add feature'`)
3. Push to branch (`git push origin feature/my-feature`)
4. Create a pull request
5. Ensure all tests pass and reports are green

## 📬 Support

For issues, questions, or suggestions, please open an issue on GitHub or contact the team.

---

**Last Updated:** November 2025  
**Status:** Production Ready ✅

Contributions are welcome! Please follow these steps to contribute:

1. Fork the repository.
2. Create a new branch for your feature or bug fix.
3. Make your changes and commit them.
4. Push your branch and create a pull request.

## License

This project is licensed under the MIT License. See the LICENSE file for details.