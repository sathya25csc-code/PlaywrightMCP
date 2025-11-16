using DemandStream.Automation.Helpers;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace DemandStream.Automation.Pages
{
    /// <summary>
    /// Page Object Model for the DemandStream Dashboard page.
    /// Represents the page shown after successful login.
    /// </summary>
    public class DashboardPage : BasePage
    {
        private readonly string _pageTitleSelector;
        private readonly string _logoutButtonSelector;

        public DashboardPage(IPage page) : base(page)
        {
            try
            {
                _pageTitleSelector = ConfigurationHelper.GetSelector("DashboardPage", "PageTitle");
                _logoutButtonSelector = ConfigurationHelper.GetSelector("DashboardPage", "LogoutButton");
            }
            catch (KeyNotFoundException ex)
            {
                throw new InvalidOperationException("Failed to load DashboardPage selectors from configuration.", ex);
            }
        }

        /// <summary>
        /// Gets the page title from the dashboard.
        /// </summary>
        public async Task<string?> GetPageTitleAsync()
        {
            return await GetTextAsync(_pageTitleSelector);
        }

        /// <summary>
        /// Checks if the dashboard has loaded successfully.
        /// </summary>
        public async Task<bool> IsDashboardLoadedAsync()
        {
            // Debug: capture current page state
            var currentUrl = Page.Url;
            var pageTitle = await Page.TitleAsync();
            var bodyText = await Page.TextContentAsync("body");

            var isVisible = await IsElementVisibleAsync(_pageTitleSelector);

            // Accept element visibility as primary success.
            if (isVisible)
                return true;

            // Fallback 1: check URL path that indicates dashboard
            if (!string.IsNullOrEmpty(currentUrl) && currentUrl.Contains("/demandstream", StringComparison.OrdinalIgnoreCase))
                return true;

            // Fallback 2: check page title contains an expected dashboard keyword
            if (!string.IsNullOrEmpty(pageTitle) && pageTitle.Contains("Inventory", StringComparison.OrdinalIgnoreCase))
                return true;

            // Fallback 3: check for a client-side JS marker that identifies the dashboard
            if (!string.IsNullOrEmpty(bodyText) && bodyText.Contains("var current_page='demandstream'", StringComparison.OrdinalIgnoreCase))
                return true;

            // Persist diagnostic artifacts for post-mortem and fail
            string resultDir = Path.Combine(Directory.GetCurrentDirectory(), "TestResults");
            Directory.CreateDirectory(resultDir);

            var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff");
            var screenshotPath = Path.Combine(resultDir, $"dashboard-failure-{timestamp}.png");
            var htmlPath = Path.Combine(resultDir, $"dashboard-failure-{timestamp}.html");

            try
            {
                await Page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath, FullPage = true });
            }
            catch
            {
                // ignore screenshot failures
            }

            try
            {
                var content = await Page.ContentAsync();
                await File.WriteAllTextAsync(htmlPath, content ?? string.Empty);
            }
            catch
            {
                // ignore html write failures
            }

            var bodyPreview = bodyText != null ? bodyText.Substring(0, Math.Min(200, bodyText.Length)) : "(no body text)";
            throw new Exception(
                $"Dashboard selector '{_pageTitleSelector}' not found. " +
                $"URL: {currentUrl}, Title: {pageTitle}, Body preview: {bodyPreview}. " +
                $"Diagnostic files: {screenshotPath} , {htmlPath}");
        }

        /// <summary>
        /// Clicks the logout button.
        /// </summary>
        public async Task LogoutAsync()
        {
            await ClickAsync(_logoutButtonSelector);
        }
    }
}
