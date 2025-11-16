using NUnit.Framework;
using Reqnroll;
using System.Threading.Tasks;

namespace demandstream_automation.Steps
{
    [Binding]
    public class LoginSteps
    {
        private readonly LoginPage _loginPage;
        private readonly DashboardPage _dashboardPage;

        public LoginSteps(LoginPage loginPage, DashboardPage dashboardPage)
        {
            _loginPage = loginPage;
            _dashboardPage = dashboardPage;
        }

        [Given(@"I navigate to the login page")]
        public async Task GivenINavigateToTheLoginPage()
        {
            await _loginPage.NavigateToLoginPage();
        }

        [When(@"I enter username '(.*)' and password '(.*)'")]
        public async Task WhenIEnterUsernameAndPassword(string username, string password)
        {
            await _loginPage.EnterCredentials(username, password);
        }

        [When(@"I click the login button")]
        public async Task WhenIClickTheLoginButton()
        {
            await _loginPage.SubmitLogin();
        }

        [Then(@"I should be redirected to the dashboard")]
        public async Task ThenIShouldBeRedirectedToTheDashboard()
        {
            Assert.IsTrue(await _dashboardPage.IsDashboardVisible(), "Dashboard is not visible.");
        }
    }
}