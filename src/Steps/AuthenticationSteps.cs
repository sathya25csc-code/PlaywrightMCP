using DemandStream.Automation.Helpers;
using DemandStream.Automation.Pages;
using DemandStream.Automation.Support;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DemandStream.Automation.Steps
{
    /// <summary>
    /// Step definitions for authentication scenarios.
    /// Supports both direct credentials and JSON-driven test data.
    /// </summary>
    [Binding]
    public class AuthenticationSteps
    {
        private readonly TestScenarioContext _scenarioContext;
        private LoginPage? _loginPage;

        public AuthenticationSteps(TestScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext ?? throw new ArgumentNullException(nameof(scenarioContext));
        }

        private LoginPage LoginPage => _loginPage ??= new LoginPage(_scenarioContext.BrowserDriver.Page);

        /// <summary>
        /// Given: User navigates to the login page.
        /// </summary>
        [Given("the user navigates to the login page")]
        public async Task GivenUserNavigatesToLoginPage()
        {
            await LoginPage.NavigateToLoginAsync();
        }

        /// <summary>
        /// When: User enters credentials and clicks login.
        /// Supports multiple approaches:
        /// - When I login with username "user@test.com" and password "pass123"
        /// - When I login with JSON data "Users[0]"
        /// </summary>
        [When(@"I login with username ""(.+)"" and password ""(.+)""")]
        public async Task WhenLoginWithCredentials(string username, string password)
        {
            await LoginPage.LoginAsync(username, password);
            await Task.Delay(2000); // Allow page to transition
        }

        /// <summary>
        /// When: User logs in using JSON-driven test data.
        /// Example: When I login with JSON data "Users[0]"
        /// </summary>
        [When(@"I login with JSON data ""(.+)""")]
        public async Task WhenLoginWithJsonData(string jsonPath)
        {
            var userData = _scenarioContext.TestDataHelper.GetDataAsDict(jsonPath);
            
            if (!userData.ContainsKey("Username") || !userData.ContainsKey("Password"))
                throw new InvalidOperationException($"JSON path {jsonPath} must contain 'Username' and 'Password' fields.");

            await LoginPage.LoginAsync(userData["Username"], userData["Password"]);
            await Task.Delay(2000); // Allow page to transition
        }

        /// <summary>
        /// When: User enters username.
        /// </summary>
        [When(@"the user enters username ""(.+)""")]
        public async Task WhenEnterUsername(string username)
        {
            await LoginPage.EnterUsernameAsync(username);
        }

        /// <summary>
        /// When: User enters password.
        /// </summary>
        [When(@"the user enters password ""(.+)""")]
        public async Task WhenEnterPassword(string password)
        {
            await LoginPage.EnterPasswordAsync(password);
        }

        /// <summary>
        /// When: User clicks the login button.
        /// </summary>
        [When("the user clicks the login button")]
        public async Task WhenClickLoginButton()
        {
            await LoginPage.ClickLoginAsync();
            await Task.Delay(2000); // Allow page to transition
        }

        /// <summary>
        /// Then: Verify login was successful (dashboard loaded).
        /// </summary>
        [Then("the user should be logged in")]
        public async Task ThenUserLoggedIn()
        {
            var dashboardPage = new DashboardPage(_scenarioContext.BrowserDriver.Page);
            var isLoaded = await dashboardPage.IsDashboardLoadedAsync();
            if (!isLoaded)
                throw new Exception("Dashboard did not load after login. Login may have failed.");
        }

        /// <summary>
        /// Then: Verify login failed (error message displayed).
        /// </summary>
        [Then("the user should see an error message")]
        public async Task ThenErrorMessageShown()
        {
            // Use the more robust GetErrorMessageAsync which falls back to body text search
            var errorMessage = await LoginPage.GetErrorMessageAsync();
            if (string.IsNullOrEmpty(errorMessage))
                throw new Exception("Expected error message not displayed on login page.");
        }

        /// <summary>
        /// Then: Verify specific error message content.
        /// </summary>
        [Then(@"the error message should contain ""(.+)""")]
        public async Task ThenErrorMessageContains(string expectedText)
        {
            var errorMessage = await LoginPage.GetErrorMessageAsync();
            if (string.IsNullOrEmpty(errorMessage) || !errorMessage.Contains(expectedText))
                throw new Exception($"Expected error message to contain '{expectedText}' but got: {errorMessage}");
        }

        /// <summary>
        /// Then: Verify specific error message is displayed with exact text.
        /// </summary>
        [Then(@"the user should see an error message ""(.+)""")]
        public async Task ThenUserShouldSeeErrorMessage(string expectedMessage)
        {
            var errorMessage = await LoginPage.GetErrorMessageAsync();
            if (string.IsNullOrEmpty(errorMessage))
                throw new Exception($"Expected error message '{expectedMessage}' but no error message was displayed.");
            if (!errorMessage.Contains(expectedMessage))
                throw new Exception($"Expected error message to contain '{expectedMessage}' but got: '{errorMessage}'");
        }

        /// <summary>
        /// Then: User waits for specified seconds (useful for waiting for page transitions).
        /// </summary>
        [Then(@"the user waits for (\d+) seconds?")]
        public async Task ThenUserWaitsForSeconds(int seconds)
        {
            if (seconds < 0)
                throw new ArgumentException("Wait duration cannot be negative.");
            await Task.Delay(seconds * 1000);
        }
    }
}
