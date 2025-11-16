# Quick Reference Card

## 🚀 Most Common Commands

```bash
# Build and test
dotnet build
dotnet test

# Run specific feature
dotnet test --filter "Category=Authentication"

# Generate reports
dotnet test --logger "trx;LogFileName=TestResults.trx" --results-directory ./TestResults

# Run in headless mode (default)
dotnet test

# Run with browser visible (for debugging)
# Edit appsettings.json: "Headless": false, then run tests
```

## 🔐 Credential Setup (Pick One)

### User-Secrets (Recommended)
```bash
dotnet user-secrets init
dotnet user-secrets set "MCP_USERNAME" "user@test.com"
dotnet user-secrets set "MCP_PASSWORD" "pass123"
```

### Environment Variables
```powershell
# PowerShell
$env:MCP_USERNAME = "user@test.com"
$env:MCP_PASSWORD = "pass123"
```

## 📁 Key Files & Purposes

| File | Purpose |
|------|---------|
| `appsettings.json` | Browser config, selectors, base URL |
| `testdata.json` | Test data (users, forms) for scenarios |
| `Features/**/*.feature` | Gherkin BDD scenarios |
| `Steps/*.cs` | Step definitions |
| `Pages/*.cs` | Page Object Models |
| `Helpers/ConfigurationHelper.cs` | Load config + secrets |
| `Helpers/JsonToBddHelper.cs` | JSON → BDD table conversion |
| `Support/TestBase.cs` | Hooks + ExtentReports integration |

## 🧪 Writing a Feature

```gherkin
Feature: My Feature
  
  Scenario: User does something
    Given the user navigates to the login page
    When I login with JSON data "Users[0]"
    Then the user should be logged in
```

## 🔗 Writing a Step Definition

```csharp
[When(@"I do something with ""(.+)""")]
public async Task WhenDoSomething(string value)
{
    var userData = _scenarioContext.TestDataHelper.GetValue("Users[0]", "Username");
    await _scenarioContext.BrowserDriver.Page.FillAsync("[selector]", value);
}
```

## 📊 Reports

- **HTML Report:** `TestResults/extent-report.html` (open in browser)
- **TRX Report:** `TestResults/TestResults.trx` (NUnit format)
- **Screenshots:** `TestResults/*.png` (captured on failure)

## 🐛 Debug Checklist

- [ ] Is Playwright installed? `npx playwright install --with-deps`
- [ ] Are credentials set? `dotnet user-secrets list`
- [ ] Is selector correct in `appsettings.json`?
- [ ] Are selectors visible? Set `Headless: false` to watch browser
- [ ] Check screenshots in `TestResults/`
- [ ] Run with verbose output: `dotnet test --verbosity detailed`

## 🌐 Navigate via URL

```csharp
await _scenarioContext.BrowserDriver.Page.GotoAsync("http://demandstream.firestreamonline.com/");
```

## ⏱️ Wait for Element

```csharp
await _scenarioContext.BrowserDriver.Page.WaitForSelectorAsync("[selector]", new() { Timeout = 10000 });
```

## 📷 Take Screenshot

```csharp
var screenshotPath = await _driver.TakeScreenshotAsync("my-screenshot.png");
```

## 📝 Log to Extent Report

See `TestBase.cs` for examples:
```csharp
_currentTest?.Log(Status.Info, "Test message");
_currentTest?.Log(Status.Pass, "Test passed");
_currentTest?.Log(Status.Fail, "Test failed");
_currentTest?.AddScreenCaptureFromPath(screenshotPath);
```

---

**Quick Links:**
- [Playwright .NET Docs](https://playwright.dev/dotnet/)
- [Reqnroll Docs](https://docs.reqnroll.net/)
- [NUnit Docs](https://docs.nunit.org/)
- [Gherkin Syntax](https://cucumber.io/docs/gherkin/)
