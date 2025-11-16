using System;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace DemandStreamAutomation.Pages
{
    public abstract class BasePage
    {
        protected readonly IPage Page;

        protected BasePage(IPage page)
        {
            Page = page;
        }

        public async Task NavigateToAsync(string url)
        {
            await Page.GotoAsync(url);
        }

        public async Task<string> GetPageTitleAsync()
        {
            return await Page.TitleAsync();
        }

        public async Task ClickAsync(string selector)
        {
            await Page.ClickAsync(selector);
        }

        public async Task FillAsync(string selector, string value)
        {
            await Page.FillAsync(selector, value);
        }

        public async Task<string> GetTextAsync(string selector)
        {
            return await Page.InnerTextAsync(selector);
        }
    }
}