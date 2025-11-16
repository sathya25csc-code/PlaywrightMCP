using System.Threading.Tasks;
using Microsoft.Playwright;

namespace demandstream_automation.src.Pages
{
    public class LoginPage : BasePage
    {
        private readonly IPage _page;

        public LoginPage(IPage page) : base(page)
        {
            _page = page;
        }

        private ILocator UsernameField => _page.Locator("input[name='username']");
        private ILocator PasswordField => _page.Locator("input[name='password']");
        private ILocator LoginButton => _page.Locator("button[type='submit']");

        public async Task EnterUsername(string username)
        {
            await UsernameField.FillAsync(username);
        }

        public async Task EnterPassword(string password)
        {
            await PasswordField.FillAsync(password);
        }

        public async Task ClickLoginButton()
        {
            await LoginButton.ClickAsync();
        }

        public async Task Login(string username, string password)
        {
            await EnterUsername(username);
            await EnterPassword(password);
            await ClickLoginButton();
        }
    }
}