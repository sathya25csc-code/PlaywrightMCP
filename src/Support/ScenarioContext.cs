using DemandStream.Automation.Drivers;
using DemandStream.Automation.Helpers;
using Reqnroll;
using System;
using System.Threading.Tasks;

namespace DemandStream.Automation.Support
{
    /// <summary>
    /// Manages test context per scenario, including browser driver, configuration, and test data helpers.
    /// </summary>
    public class TestScenarioContext : IDisposable
    {
        public BrowserDriver BrowserDriver { get; }
        public JsonToBddHelper TestDataHelper { get; }
        public ConfigurationHelper Configuration { get; }

        private TestScenarioContext()
        {
            BrowserDriver = new BrowserDriver();
            TestDataHelper = new JsonToBddHelper();
            Configuration = new ConfigurationHelper();
        }

        private static readonly Lazy<TestScenarioContext> _instance = 
            new Lazy<TestScenarioContext>(() => new TestScenarioContext());

        public static TestScenarioContext Current => _instance.Value;

        public async Task InitializeAsync()
        {
            var config = ConfigurationHelper.GetBrowserConfig();
            await BrowserDriver.InitializeBrowserAsync(config.BrowserType, config.Headless);
            await BrowserDriver.InitializeContextAndPageAsync();
        }

        public async Task CleanupAsync()
        {
            await BrowserDriver.CloseContextAsync();
        }

        public void Dispose()
        {
            BrowserDriver.CloseContextAsync().Wait();
        }
    }
}
