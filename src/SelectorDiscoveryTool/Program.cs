using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SelectorDiscovery
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("🔍 DemandStream Selector Discovery Tool");
            Console.WriteLine(new string('=', 70));
            Console.WriteLine("This tool will launch a browser to inspect the DemandStream login page.");
            Console.WriteLine(new string('=', 70) + "\n");

            var baseUrl = "http://demandstream.firestreamonline.com/";
            IPlaywright? playwright = null;
            IBrowser? browser = null;
            IPage? page = null;

            try
            {
                // Initialize Playwright
                playwright = await Playwright.CreateAsync();
                browser = await playwright.Chromium.LaunchAsync(new() { Headless = false });
                page = await browser.NewPageAsync();

                Console.WriteLine($"🌐 Navigating to: {baseUrl}");
                await page.GotoAsync(baseUrl);
                await Task.Delay(3000); // Wait for page to load
                Console.WriteLine("✅ Page loaded successfully\n");

                Console.WriteLine("⏳ Keep the browser open to interact with the page.");
                Console.WriteLine("   Press ENTER here when you're ready to scan for selectors...\n");
                Console.ReadLine();

                // Scan for input fields
                Console.WriteLine("\n📝 SCANNING FOR INPUT FIELDS...");
                Console.WriteLine(new string('-', 70));
                var allInputs = await page.QuerySelectorAllAsync("input");
                Console.WriteLine($"Found {allInputs.Count} input field(s)\n");

                for (int i = 0; i < allInputs.Count; i++)
                {
                    var input = allInputs[i];
                    var type = await input.GetAttributeAsync("type") ?? "text";
                    var name = await input.GetAttributeAsync("name") ?? "";
                    var id = await input.GetAttributeAsync("id") ?? "";
                    var placeholder = await input.GetAttributeAsync("placeholder") ?? "";
                    var dataTestId = await input.GetAttributeAsync("data-testid") ?? "";
                    var isVisible = await input.IsVisibleAsync();

                    Console.WriteLine($"  Input {i}: ({(isVisible ? "✅ VISIBLE" : "❌ HIDDEN")})");
                    Console.WriteLine($"    Type: {type}");
                    if (!string.IsNullOrEmpty(name)) Console.WriteLine($"    Name: {name}");
                    if (!string.IsNullOrEmpty(id)) Console.WriteLine($"    ID: {id}");
                    if (!string.IsNullOrEmpty(placeholder)) Console.WriteLine($"    Placeholder: {placeholder}");
                    if (!string.IsNullOrEmpty(dataTestId)) Console.WriteLine($"    Data-TestID: {dataTestId}");

                    // Generate selectors
                    var selectors = new List<string>();
                    if (!string.IsNullOrEmpty(id)) selectors.Add($"#{id}");
                    if (!string.IsNullOrEmpty(name)) selectors.Add($"input[name='{name}']");
                    if (!string.IsNullOrEmpty(dataTestId)) selectors.Add($"[data-testid='{dataTestId}']");
                    selectors.Add($"input[type='{type}']");

                    Console.WriteLine("    Available selectors:");
                    foreach (var selector in selectors.Where(s => !string.IsNullOrEmpty(s)))
                    {
                        Console.WriteLine($"      • {selector}");
                    }
                    Console.WriteLine();
                }

                // Scan for buttons
                Console.WriteLine("\n🔘 SCANNING FOR BUTTONS...");
                Console.WriteLine(new string('-', 70));
                var buttons = await page.QuerySelectorAllAsync("button");
                Console.WriteLine($"Found {buttons.Count} button(s)\n");

                for (int i = 0; i < buttons.Count; i++)
                {
                    var button = buttons[i];
                    var type = await button.GetAttributeAsync("type") ?? "button";
                    var text = (await button.TextContentAsync() ?? "").Trim();
                    var id = await button.GetAttributeAsync("id") ?? "";
                    var dataTestId = await button.GetAttributeAsync("data-testid") ?? "";
                    var isVisible = await button.IsVisibleAsync();

                    Console.WriteLine($"  Button {i}: ({(isVisible ? "✅ VISIBLE" : "❌ HIDDEN")})");
                    Console.WriteLine($"    Type: {type}");
                    if (!string.IsNullOrEmpty(text)) Console.WriteLine($"    Text: {text}");
                    if (!string.IsNullOrEmpty(id)) Console.WriteLine($"    ID: {id}");
                    if (!string.IsNullOrEmpty(dataTestId)) Console.WriteLine($"    Data-TestID: {dataTestId}");

                    var selectors = new List<string>();
                    if (!string.IsNullOrEmpty(id)) selectors.Add($"#{id}");
                    if (!string.IsNullOrEmpty(dataTestId)) selectors.Add($"[data-testid='{dataTestId}']");
                    if (!string.IsNullOrEmpty(text)) selectors.Add($"button:has-text('{text}')");
                    selectors.Add($"button[type='{type}']");

                    Console.WriteLine("    Available selectors:");
                    foreach (var selector in selectors.Where(s => !string.IsNullOrEmpty(s)))
                    {
                        Console.WriteLine($"      • {selector}");
                    }
                    Console.WriteLine();
                }

                // Take screenshot
                Console.WriteLine("\n📸 Taking screenshot...");
                await page.ScreenshotAsync(new() { Path = "selector-discovery-screenshot.png" });
                Console.WriteLine("✅ Screenshot saved to: selector-discovery-screenshot.png\n");

                // Summary
                Console.WriteLine(new string('=', 70));
                Console.WriteLine("📌 RECOMMENDED SELECTORS FOR APPSETTINGS.JSON:\n");
                Console.WriteLine("Copy this JSON into your appsettings.json:\n");
                Console.WriteLine("{");
                Console.WriteLine("  \"Selectors\": {");
                Console.WriteLine("    \"LoginPage\": {");
                Console.WriteLine("      \"UsernameField\": \"input[type='text']\",");
                Console.WriteLine("      \"PasswordField\": \"input[type='password']\",");
                Console.WriteLine("      \"LoginButton\": \"button[type='submit']\",");
                Console.WriteLine("      \"ErrorMessage\": \".error-message, .alert, [role='alert']\"");
                Console.WriteLine("    }");
                Console.WriteLine("  }");
                Console.WriteLine("}\n");
                Console.WriteLine("If you found more specific selectors above, use those instead!\n");
                Console.WriteLine(new string('=', 70));
                Console.WriteLine("\nPress ENTER to close the browser and exit...");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
            finally
            {
                if (page != null) await page.CloseAsync();
                if (browser != null) await browser.CloseAsync();
                if (playwright != null) playwright.Dispose();
                Console.WriteLine("👋 Browser closed. Goodbye!");
            }
        }
    }
}
