using Microsoft.Playwright;
using System;
using System.IO;
using System.Threading.Tasks;

namespace DemandStream.Automation.Drivers
{
    /// <summary>
    /// Manages Playwright browser instances and contexts.
    /// Handles browser initialization, context creation, and cleanup.
    /// </summary>
    public class BrowserDriver
    {
        private static IBrowser? _browser;
        private IBrowserContext? _context;
        private IPage? _page;

        public IPage Page => _page ?? throw new InvalidOperationException("Page not initialized.");
        public IBrowserContext Context => _context ?? throw new InvalidOperationException("Context not initialized.");

        /// <summary>
        /// Initializes a shared browser instance (singleton pattern).
        /// </summary>
        public static async Task<IBrowser> InitializeBrowserAsync(string browserType = "chromium", bool headless = true)
        {
            if (_browser != null)
                return _browser;

            var playwright = await Playwright.CreateAsync();

            _browser = browserType.ToLower() switch
            {
                "firefox" => await playwright.Firefox.LaunchAsync(new() { Headless = headless }),
                "chromium" => await playwright.Chromium.LaunchAsync(new() { Headless = headless }),
                _ => await playwright.Chromium.LaunchAsync(new() { Headless = headless })
            };

            return _browser;
        }

        /// <summary>
        /// Creates a new browser context and page for a test.
        /// </summary>
        public async Task InitializeContextAndPageAsync()
        {
            if (_browser == null)
                throw new InvalidOperationException("Browser not initialized. Call InitializeBrowserAsync first.");

            _context = await _browser.NewContextAsync();
            _page = await _context.NewPageAsync();
        }

        /// <summary>
        /// Closes the current context and page.
        /// </summary>
        public async Task CloseContextAsync()
        {
            if (_page != null)
            {
                await _page.CloseAsync();
                _page = null;
            }

            if (_context != null)
            {
                await _context.CloseAsync();
                _context = null;
            }
        }

        /// <summary>
        /// Closes the shared browser instance.
        /// </summary>
        public static async Task CloseBrowserAsync()
        {
            if (_browser != null)
            {
                await _browser.CloseAsync();
                _browser = null;
            }
        }

        /// <summary>
        /// Takes a screenshot and saves it to the specified path.
        /// </summary>
        public async Task<string> TakeScreenshotAsync(string fileName)
        {
            var screenshotPath = Path.Combine(Directory.GetCurrentDirectory(), "TestResults", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(screenshotPath)!);

            await _page!.ScreenshotAsync(new() { Path = screenshotPath });
            return screenshotPath;
        }
    }
}
