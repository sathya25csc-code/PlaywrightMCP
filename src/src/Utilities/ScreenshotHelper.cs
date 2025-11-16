using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace DemandStreamAutomation.Utilities
{
    public static class ScreenshotHelper
    {
        public static async Task CaptureScreenshotAsync(IPage page, string fileName)
        {
            var screenshotPath = Path.Combine("Screenshots", $"{fileName}.png");
            Directory.CreateDirectory(Path.GetDirectoryName(screenshotPath));
            await page.ScreenshotAsync(new ScreenshotOptions { Path = screenshotPath });
        }
    }
}