# Project Overview - MCP Playwright C# NUnit BDD Automation

> NOTE: The project source for the demandstream automation lives under `src/demandstream-automation` in the repository root. This document describes the files and structure inside that folder.

## 📚 Directory Guide

### Root Level Files (inside `src/demandstream-automation`)
```
📄 appsettings.json          → Application configuration (selectors, browser config, base URL)
📄 testdata.json             → Test data for BDD scenarios (JSON-driven inputs)
📄 demandstream-automation.csproj → NuGet package definitions
📄 nunit.runsettings         → NUnit parallel execution configuration
📄 .gitignore                → Git exclusions (secrets, build artifacts, etc.)
```

### Documentation Files
```
📄 README.md                 → Complete user guide (getting started, step reference, troubleshooting)
📄 SETUP.md                  → Detailed setup instructions (credentials, Playwright, CI/CD secrets)
📄 QUICK_REFERENCE.md        → Developer quick reference (commands, common tasks)
📄 IMPLEMENTATION_SUMMARY.md  → This implementation summary and next steps
```

### CI/CD
```
📁 .github/
  📁 workflows/
    📄 automation-tests.yml  → GitHub Actions workflow (install, build, test, upload reports)
  📄 SECRETS_SETUP.md        → Guide for setting up GitHub Secrets
```

### Source Code - Drivers & Browser Management
```
📁 Drivers/
  📄 BrowserDriver.cs        → Playwright browser lifecycle (launch, context, page, cleanup)
```

### Source Code - Page Objects (POM Pattern)
```
📁 Pages/
  📄 BasePage.cs             → Abstract base class with common element interactions
  📄 LoginPage.cs            → Login page object model (selectors, actions)
  📄 DashboardPage.cs        → Dashboard page object model
```

### Source Code - BDD Features (Gherkin)
```
📁 Features/
  📁 Authentication/
    📄 Login.feature         → Login scenarios (direct creds, JSON data, scenario outlines)
  📁 Navigation/
    📄 Dashboard.feature     → Navigation and dashboard scenarios
  📄 Common.feature          → Shared scenario context
```

### Source Code - BDD Step Definitions
```
📁 Steps/
  📄 AuthenticationSteps.cs  → Login step definitions (hardcoded and JSON-driven)
  📄 CommonSteps.cs          → Reusable common steps (wait, navigate, verify)
```

### Source Code - Test Support & Hooks
```
📁 Support/
  📄 ScenarioContext.cs      → Per-scenario test state (driver, config, helpers)
  📄 TestBase.cs             → Reqnroll hooks [Before/AfterTestRun/Scenario]
                               ExtentReports initialization, screenshot on failure
```

### Source Code - Helpers & Utilities
```
📁 Helpers/
  📄 ConfigurationHelper.cs  → Load config (appsettings, user-secrets, env vars)
  📄 JsonToBddHelper.cs      → Convert JSON test data to BDD tables/dictionaries
```

---

## 🎯 Component Interactions

```
┌─────────────────────────────────────────────────────────────┐
│                    Feature Files (.feature)                  │
│  (Define scenarios in Gherkin language)                      │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ↓
┌─────────────────────────────────────────────────────────────┐
│              Step Definitions (.cs)                          │
│  (Match Gherkin steps to C# methods)                         │
│  AuthenticationSteps.cs, CommonSteps.cs                      │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ↓
┌─────────────────────────────────────────────────────────────┐
│          Page Objects & Helpers                              │
│  ┌──────────────────┐  ┌──────────────────┐                 │
│  │  LoginPage.cs    │  │  ConfigHelper.cs │                 │
│  │  DashboardPage   │  │  JsonToBddHelper │                 │
│  └──────────────────┘  └──────────────────┘                 │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ↓
┌─────────────────────────────────────────────────────────────┐
│              BrowserDriver.cs                                │
│  (Playwright API: Page, Context, Browser)                    │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ↓
┌─────────────────────────────────────────────────────────────┐
│         Playwright & System APIs                             │
│  (Browser automation, network, DOM interaction)              │
└─────────────────────────────────────────────────────────────┘

Additional Components:
├─ ScenarioContext: Manages driver & helpers per scenario
├─ TestBase: Reqnroll hooks, ExtentReports logging
├─ ConfigurationHelper: Load settings + credentials
├─ appsettings.json: External configuration
└─ testdata.json: External test data
```

---

## 🔄 Data Flow: JSON-Driven BDD

```
testdata.json
    │
    ↓
JsonToBddHelper.GetDataAsDict("Users[0]")
    │
    ↓
Step Definition receives dictionary
    │
    ├─ Extract "Username" → LoginPage.EnterUsernameAsync()
    └─ Extract "Password" → LoginPage.EnterPasswordAsync()
    │
    ↓
Page Object executes via BrowserDriver
    │
    ↓
Playwright fills form fields on website
```

---

## 📊 Test Execution Flow

```
1. dotnet test (User runs this)
       ↓
2. [BeforeTestRun] Hook
   └─ Initialize ExtentReports
       ↓
3. For Each Scenario:
   ├─ [BeforeScenario] Hook
   │  └─ Launch browser, create context
   │
   ├─ Execute Steps
   │  └─ Step definitions interact with page objects
   │
   └─ [AfterScenario] Hook
      ├─ If test failed: capture screenshot
      ├─ Log test status to ExtentReports
      └─ Close browser context
       ↓
4. [AfterTestRun] Hook
   └─ Flush ExtentReports to disk (extent-report.html)
       ↓
5. TRX Output
   └─ Generated by dotnet test --logger trx
       ↓
6. TestResults/
   ├─ extent-report.html (beautiful HTML report)
   ├─ TestResults.trx (NUnit XML)
   └─ *.png (failure screenshots)
```

---

## 🔐 Credentials Resolution Order

```
Step Definition needs username/password
    ↓
Check 1: Environment Variable (MCP_USERNAME, MCP_PASSWORD)
    ├─ If found → Use it ✅
    └─ If not found → Check next
        ↓
Check 2: User-Secrets (local development)
    ├─ If found → Use it ✅
    └─ If not found → Check next
        ↓
Check 3: testdata.json (demo fallback)
    ├─ If found → Use it ✅
    └─ If not found → THROW ERROR ❌

Priority: ENV VAR > USER-SECRETS > testdata.json
```

---

## 📦 Dependency Tree

```
demandstream-automation.csproj
├─ Microsoft.Playwright 1.42.0
│  └─ Cross-browser automation
├─ NUnit 4.1.0
│  └─ Test runner & assertions
├─ Reqnroll 2.0.0
│  └─ BDD Gherkin parsing
├─ Reqnroll.NUnit 2.0.0
│  └─ Reqnroll + NUnit integration
├─ AventStack.ExtentReports 4.1.0
│  └─ HTML test reporting
├─ Microsoft.Extensions.Configuration 8.0.0
│  ├─ appsettings.json loading
│  ├─ User-secrets support
│  └─ Environment variable binding
├─ Microsoft.Extensions.Configuration.Json 8.0.0
│  └─ JSON file support
├─ Microsoft.Extensions.Configuration.UserSecrets 8.0.0
│  └─ User-secrets provider
├─ Microsoft.Extensions.Configuration.EnvironmentVariables 8.0.0
│  └─ Environment variable provider
└─ System.Text.Json 8.0.0
   └─ JSON parsing (testdata.json)
```

---

## 🚀 Quick Operation Workflows

### Local Development Workflow
```
1. dotnet restore
2. npx playwright install --with-deps
3. dotnet user-secrets set "MCP_USERNAME" "..."
4. dotnet user-secrets set "MCP_PASSWORD" "..."
5. dotnet test --verbosity detailed
6. open TestResults/extent-report.html
```

### Adding a New Feature
```
1. Create Features/MyFeature/MyTest.feature
2. Write Gherkin scenarios
3. Create Steps/MyTestSteps.cs with [When/Then] methods
4. Create Pages/MyPage.cs inheriting from BasePage
5. Update appsettings.json with selectors
6. Run: dotnet test --filter "Category=MyFeature"
```

### CI/CD Trigger
```
1. Push commit to main/develop
2. GitHub Actions workflow starts
3. Installs .NET, Node, Playwright
4. Runs: dotnet test --logger trx
5. Uses MCP_USERNAME/MCP_PASSWORD from GitHub Secrets
6. Uploads TRX + ExtentReports + screenshots as artifacts
7. Posts results summary to PR
```

---

## 📋 Key Concepts

### Page Object Model (POM)
- **BasePage** provides common methods (Fill, Click, Wait, etc.)
- **LoginPage**, **DashboardPage** inherit from BasePage
- Selectors are externalized in `appsettings.json`
- Test code calls page methods, not directly manipulate DOM

### BDD with Reqnroll
- Gherkin `.feature` files describe test scenarios in plain English
- Step definitions in C# map Gherkin steps to code
- Reqnroll generates test cases recognized by NUnit
- `[Binding]` classes contain step definitions with `[Given/When/Then]` attributes

### JSON-Driven Data
- `testdata.json` contains test inputs (users, forms, etc.)
- `JsonToBddHelper` converts JSON to dictionaries
- Step definitions extract data and pass to page objects
- Decouples test data from code

### ExtentReports Integration
- Initialized in `[BeforeTestRun]` hook
- Test created and logged in `[BeforeScenario]`
- Screenshots captured and attached in `[AfterScenario]`
- Report flushed to disk in `[AfterTestRun]`
- HTML output rich with formatting, charts, drill-down

### Parallel Execution
- NUnit runs tests in parallel (configured in `nunit.runsettings`)
- Each scenario gets its own browser context
- No shared state between tests (safe parallelization)
- Faster test runs on multi-core machines

---

## 🔍 File Reading Guide

For different audiences:

### 👤 **For Test Engineers**
1. Start: `README.md` → Quick Start section
2. Then: `SETUP.md` → Credentials setup
3. Then: `Features/**/*.feature` → Read test scenarios
4. Then: `QUICK_REFERENCE.md` → Command reference

### 👨‍💻 **For Developers**
1. Start: `IMPLEMENTATION_SUMMARY.md` → Architecture overview
2. Then: `Pages/LoginPage.cs` → POM pattern example
3. Then: `Steps/AuthenticationSteps.cs` → Step definition example
4. Then: `Helpers/JsonToBddHelper.cs` → JSON conversion
5. Then: `Support/TestBase.cs` → Hooks and reporting

### 🏗️ **For Architects**
1. Start: `IMPLEMENTATION_SUMMARY.md` → Tech stack and features
2. Then: Component diagram above
3. Then: `demandstream-automation.csproj` → Dependencies
4. Then: `.github/workflows/automation-tests.yml` → CI/CD design

### 🚀 **For DevOps/SRE**
1. Start: `.github/SECRETS_SETUP.md` → GitHub Secrets configuration
2. Then: `.github/workflows/automation-tests.yml` → Workflow file
3. Then: `SETUP.md` → CI/CD best practices section
4. Then: Monitor `TestResults/` artifacts

---

## ✅ Acceptance Criteria Met

- ✅ **Tech Stack:** .NET 8, Playwright, NUnit, Reqnroll, ExtentReports
- ✅ **BDD:** Gherkin feature files with Reqnroll step definitions
- ✅ **JSON-Driven:** JsonToBddHelper for runtime data injection
- ✅ **Page Objects:** BasePage, LoginPage, DashboardPage with externalized selectors
- ✅ **Configuration:** ConfigurationHelper with env vars, user-secrets, appsettings priority
- ✅ **Reporting:** ExtentReports HTML + TRX + screenshots on failure
- ✅ **CI/CD:** GitHub Actions workflow with Playwright install, TRX logging, artifact upload
- ✅ **Secrets:** No hardcoded credentials, env var support in workflow
- ✅ **Documentation:** README (500+ lines), SETUP, QUICK_REFERENCE, IMPLEMENTATION_SUMMARY
- ✅ **Local & CI Ready:** Works locally and in GitHub Actions

---

## 📞 Getting Help

| Topic | Resource |
|-------|----------|
| How to run tests | README.md → Quick Start |
| Setup credentials | SETUP.md → Configure Credentials |
| Add new test | QUICK_REFERENCE.md + README.md |
| Debug failing test | README.md → Troubleshooting |
| CI/CD not working | .github/SECRETS_SETUP.md |
| Playwright issues | README.md → Additional Resources |

---

**Last Updated:** November 2025  
**Status:** ✅ Complete & Ready for Production
