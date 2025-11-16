using System;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace demandstream_automation.Drivers
{
    public class BrowserDriver
    {
        private IBrowser _browser;
        private IBrowserContext _context;
        private readonly string _browserType;

        public BrowserDriver(string browserType = "chromium")
        {
            _browserType = browserType;
        }

        public async Task LaunchBrowserAsync()
        {
            var playwright = await Playwright.CreateAsync();
            _browser = _browserType.ToLower() switch
            {
                "firefox" => await playwright.Firefox.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false }),
                "webkit" => await playwright.WebKit.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false }),
                _ => await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false }),
            };
            _context = await _browser.NewContextAsync();
        }

        public async Task<IBrowserContext> GetContextAsync()
        {
            return _context;
        }

        public async Task CloseBrowserAsync()
        {
            await _context.CloseAsync();
            await _browser.CloseAsync();
        }
    }
}