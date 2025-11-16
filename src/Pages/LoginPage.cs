using DemandStream.Automation.Helpers;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DemandStream.Automation.Pages
{
    /// <summary>
    /// Page Object Model for the DemandStream Login page.
    /// Encapsulates login-specific selectors and actions.
    /// </summary>
    public class LoginPage : BasePage
    {
        private readonly string _usernameSelector;
        private readonly string _passwordSelector;
        private readonly string _loginButtonSelector;
        private readonly string _errorMessageSelector;

        public LoginPage(IPage page) : base(page)
        {
            try
            {
                _usernameSelector = ConfigurationHelper.GetSelector("LoginPage", "UsernameField");
                _passwordSelector = ConfigurationHelper.GetSelector("LoginPage", "PasswordField");
                _loginButtonSelector = ConfigurationHelper.GetSelector("LoginPage", "LoginButton");
                _errorMessageSelector = ConfigurationHelper.GetSelector("LoginPage", "ErrorMessage");
            }
            catch (KeyNotFoundException ex)
            {
                throw new InvalidOperationException("Failed to load LoginPage selectors from configuration.", ex);
            }
        }

        /// <summary>
        /// Navigates to the login page.
        /// </summary>
        public async Task NavigateToLoginAsync()
        {
            var baseUrl = ConfigurationHelper.GetBaseUrl();
            await NavigateToAsync(baseUrl);
        }

        /// <summary>
        /// Fills in the username field.
        /// </summary>
        public async Task EnterUsernameAsync(string username)
        {
            await FillAsync(_usernameSelector, username);
        }

        /// <summary>
        /// Fills in the password field.
        /// </summary>
        public async Task EnterPasswordAsync(string password)
        {
            await FillAsync(_passwordSelector, password);
        }

        /// <summary>
        /// Clicks the login button.
        /// </summary>
        public async Task ClickLoginAsync()
        {
            try
            {
                // Preferred: click the configured selector
                await ClickAsync(_loginButtonSelector);
                await Task.Delay(500); // brief pause to allow navigation
                return;
            }
            catch
            {
                // fallback to pressing Enter on the password field (more reliable across markup)
                try
                {
                    await Page.PressAsync(_passwordSelector, "Enter");
                    await Task.Delay(500);
                    return;
                }
                catch
                {
                    // final fallback: submit the form via JS if selector seems to reference a form
                    try
                    {
                        var formSelector = _loginButtonSelector;
                        await Page.EvaluateAsync($"(selector) => {{ var el = document.querySelector(selector); if(el && typeof el.submit === 'function') el.submit(); }}", formSelector);
                        await Task.Delay(500);
                        return;
                    }
                    catch
                    {
                        // give up - the click failed and higher-level code will detect login failure
                    }
                }
            }
        }

        /// <summary>
        /// Performs a complete login action with username and password.
        /// </summary>
        public async Task LoginAsync(string username, string password)
        {
            await NavigateToLoginAsync();
            await EnterUsernameAsync(username);
            await EnterPasswordAsync(password);
            await ClickLoginAsync();
        }

        /// <summary>
        /// Gets the error message displayed on the login page.
        /// </summary>
        public async Task<string?> GetErrorMessageAsync()
        {
            try
            {
                // Try each selector individually without waiting
                var selectors = _errorMessageSelector.Split(',');
                foreach (var selector in selectors)
                {
                    try
                    {
                        var trimmedSelector = selector.Trim();
                        var element = await Page.QuerySelectorAsync(trimmedSelector);
                        if (element != null)
                        {
                            var text = await element.TextContentAsync();
                            if (!string.IsNullOrEmpty(text))
                                return text.Trim();
                        }
                    }
                    catch
                    {
                        // continue to next selector
                    }
                }

                // Fallback: look for common inline strings in the body
                var body = await Page.TextContentAsync("body");
                
                if (!string.IsNullOrEmpty(body) && body.Contains("Invalid", StringComparison.OrdinalIgnoreCase))
                {
                    var idx = body.IndexOf("Invalid", StringComparison.OrdinalIgnoreCase);
                    var start = Math.Max(0, idx - 30);
                    var len = Math.Min(200, body.Length - start);
                    return body.Substring(start, len).Trim();
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Checks if the error message is displayed.
        /// </summary>
        public async Task<bool> IsErrorMessageDisplayedAsync()
        {
            return await IsElementVisibleAsync(_errorMessageSelector);
        }
    }
}
