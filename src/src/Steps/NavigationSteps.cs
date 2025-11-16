using NUnit.Framework;
using Reqnroll;
using System.Threading.Tasks;

namespace demandstream_automation.Steps
{
    [Binding]
    public class NavigationSteps
    {
        private readonly DashboardPage _dashboardPage;

        public NavigationSteps(DashboardPage dashboardPage)
        {
            _dashboardPage = dashboardPage;
        }

        [Given(@"I am on the dashboard page")]
        public async Task GivenIAmOnTheDashboardPage()
        {
            await _dashboardPage.NavigateToDashboard();
        }

        [When(@"I click on the '(.*)' menu item")]
        public async Task WhenIClickOnTheMenuItem(string menuItem)
        {
            await _dashboardPage.ClickMenuItem(menuItem);
        }

        [Then(@"I should see the '(.*)' section")]
        public async Task ThenIShouldSeeTheSection(string section)
        {
            Assert.IsTrue(await _dashboardPage.IsSectionVisible(section), $"The section '{section}' is not visible.");
        }
    }
}