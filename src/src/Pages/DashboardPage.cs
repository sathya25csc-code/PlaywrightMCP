using System.Threading.Tasks;
using Microsoft.Playwright;

namespace DemandStreamAutomation.Pages
{
    public class DashboardPage : BasePage
    {
        public DashboardPage(IPage page) : base(page)
        {
        }

        // Example method to access a dashboard element
        public async Task<string> GetDashboardTitleAsync()
        {
            var titleElement = await Page.QuerySelectorAsync("h1.dashboard-title");
            return await titleElement.InnerTextAsync();
        }

        // Additional methods specific to the dashboard can be added here
    }
}