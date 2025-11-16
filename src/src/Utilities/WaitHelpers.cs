using System;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace DemandStreamAutomation.Utilities
{
    public static class WaitHelpers
    {
        public static async Task WaitForElementToBeVisibleAsync(IPage page, string selector, TimeSpan? timeout = null)
        {
            timeout ??= TimeSpan.FromSeconds(30);
            await page.Locator(selector).WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = (int)timeout.Value.TotalMilliseconds
            });
        }

        public static async Task WaitForElementToBeClickableAsync(IPage page, string selector, TimeSpan? timeout = null)
        {
            timeout ??= TimeSpan.FromSeconds(30);
            await page.Locator(selector).WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Hovered,
                Timeout = (int)timeout.Value.TotalMilliseconds
            });
        }

        public static async Task WaitForElementToBePresentAsync(IPage page, string selector, TimeSpan? timeout = null)
        {
            timeout ??= TimeSpan.FromSeconds(30);
            await page.Locator(selector).WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Attached,
                Timeout = (int)timeout.Value.TotalMilliseconds
            });
        }
    }
}