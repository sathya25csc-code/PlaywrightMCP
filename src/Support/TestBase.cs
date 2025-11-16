using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using DemandStream.Automation.Drivers;
using DemandStream.Automation.Helpers;
using Reqnroll;
using System;
using System.IO;
using System.Threading.Tasks;

namespace DemandStream.Automation.Support
{
    /// <summary>
    /// Global test hooks for Reqnroll/NUnit test lifecycle.
    /// Handles browser initialization, cleanup, screenshot capture, and ExtentReports logging.
    /// </summary>
    [Binding]
    public class TestBase
    {
        private static ExtentReports? _extentReports;
        private static ExtentTest? _currentTest;
        private readonly TestScenarioContext _scenarioContext;

        // Playwright driver for current scenario
        private BrowserDriver? _driver;

        public TestBase(TestScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext ?? throw new ArgumentNullException(nameof(scenarioContext));
        }

        /// <summary>
        /// Initializes ExtentReports (runs once before all tests).
        /// </summary>
        [BeforeTestRun]
        public static void SetupExtentReports()
        {
            var reportPath = Path.Combine(Directory.GetCurrentDirectory(), "TestResults", "extent-report.html");
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);

            var htmlReporter = new ExtentHtmlReporter(reportPath)
            {
                Config =
                {
                    Theme = AventStack.ExtentReports.Reporter.Configuration.Theme.Dark
                }
            };

            _extentReports = new ExtentReports();
            _extentReports.AttachReporter(htmlReporter);
            _extentReports.AddSystemInfo("Environment", "Automation");
            _extentReports.AddSystemInfo("Browser", ConfigurationHelper.GetBrowserConfig().BrowserType);
            _extentReports.AddSystemInfo("Base URL", ConfigurationHelper.GetBaseUrl());
        }

        /// <summary>
        /// Flushes ExtentReports and writes report to disk (runs once after all tests).
        /// </summary>
        [AfterTestRun]
        public static void TeardownExtentReports()
        {
            _extentReports?.Flush();
        }

        /// <summary>
        /// Initializes browser driver and context before each scenario.
        /// </summary>
        [BeforeScenario]
        public async Task BeforeScenarioAsync(Reqnroll.ScenarioContext scenarioContext)
        {
            // Create extent test for this scenario
            var testName = scenarioContext.ScenarioInfo.Title;
            _currentTest = _extentReports?.CreateTest(testName) 
                ?? throw new InvalidOperationException("ExtentReports not initialized");

            _currentTest.Log(Status.Info, $"Starting scenario: {testName}");

            try
            {
                // Initialize browser and context (call static method on BrowserDriver class)
                var config = ConfigurationHelper.GetBrowserConfig();
                await BrowserDriver.InitializeBrowserAsync(config.BrowserType, config.Headless);
                await _scenarioContext.BrowserDriver.InitializeContextAndPageAsync();
                _driver = _scenarioContext.BrowserDriver;

                _currentTest.Log(Status.Info, $"Browser context initialized");
            }
            catch (Exception ex)
            {
                _currentTest?.Log(Status.Error, $"Failed to initialize browser: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Cleans up browser driver after each scenario.
        /// Takes a screenshot on failure and attaches it to the report.
        /// </summary>
        [AfterScenario]
        public async Task AfterScenarioAsync(Reqnroll.ScenarioContext scenarioContext)
        {
            try
            {
                // If test failed, capture screenshot
                if (scenarioContext.TestError != null)
                {
                    var screenshotPath = await _driver!.TakeScreenshotAsync(
                        $"failure_{DateTime.Now:yyyyMMdd_HHmmss}.png");

                    _currentTest?.Log(Status.Fail, $"Test failed with error: {scenarioContext.TestError.Message}");
                    _currentTest?.AddScreenCaptureFromPath(screenshotPath);
                }
                else
                {
                    _currentTest?.Log(Status.Pass, "Test passed successfully");
                }
            }
            catch (Exception ex)
            {
                _currentTest?.Log(Status.Warning, $"Error during cleanup: {ex.Message}");
            }
            finally
            {
                // Close browser context
                if (_driver != null)
                {
                    await _driver.CloseContextAsync();
                }
            }
        }

        /// <summary>
        /// IAsyncLifetime implementation for NUnit integration (removed).
        /// </summary>
        public async Task InitializeAsync()
        {
            await Task.CompletedTask;
        }

        /// <summary>
        /// IAsyncLifetime implementation for NUnit integration (removed).
        /// </summary>
        public async Task DisposeAsync()
        {
            if (_driver != null)
            {
                await _driver.CloseContextAsync();
            }
        }
    }
}
