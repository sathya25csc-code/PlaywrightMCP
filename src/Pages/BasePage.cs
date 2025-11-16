using Microsoft.Playwright;
using System;
using System.Threading.Tasks;

namespace DemandStream.Automation.Pages
{
    /// <summary>
    /// Base Page Object Model class with common methods for all pages.
    /// </summary>
    public abstract class BasePage
    {
        protected readonly IPage Page;

        protected BasePage(IPage page)
        {
            Page = page ?? throw new ArgumentNullException(nameof(page));
        }

        /// <summary>
        /// Navigates to the specified URL.
        /// </summary>
        public virtual async Task NavigateToAsync(string url)
        {
            await Page.GotoAsync(url);
        }

        /// <summary>
        /// Fills a text input field.
        /// </summary>
        public virtual async Task FillAsync(string selector, string value)
        {
            await Page.FillAsync(selector, value);
        }

        /// <summary>
        /// Clicks an element.
        /// </summary>
        public virtual async Task ClickAsync(string selector)
        {
            await Page.ClickAsync(selector);
        }

        /// <summary>
        /// Gets the text content of an element.
        /// </summary>
        public virtual async Task<string?> GetTextAsync(string selector)
        {
            return await Page.TextContentAsync(selector);
        }

        /// <summary>
        /// Waits for an element to be visible.
        /// </summary>
        public virtual async Task WaitForElementAsync(string selector, int timeoutMs = 30000)
        {
            await Page.WaitForSelectorAsync(selector, new() { Timeout = timeoutMs });
        }

        /// <summary>
        /// Checks if an element is visible.
        /// </summary>
        public virtual async Task<bool> IsElementVisibleAsync(string selector)
        {
            try
            {
                var element = await Page.QuerySelectorAsync(selector);
                return element != null && await element.IsVisibleAsync();
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Waits for navigation after an action.
        /// </summary>
        public virtual async Task WaitForNavigationAsync(Func<Task> action)
        {
            await Task.WhenAll(
                Page.WaitForNavigationAsync(),
                action()
            );
        }
    }
}
