using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.UserSecrets;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace DemandStream.Automation.Helpers
{
    /// <summary>
    /// Loads configuration from appsettings.json, user-secrets, and environment variables.
    /// Priority: Environment Variables > User Secrets > appsettings.json
    /// </summary>
    public class ConfigurationHelper
    {
        private static IConfiguration? _configuration;
        private const string UserSecretsId = "demandstream-automation-secrets";

        public static IConfiguration GetConfiguration()
        {
            if (_configuration != null)
                return _configuration;

            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddUserSecrets(typeof(ConfigurationHelper).Assembly, optional: true)
                .AddEnvironmentVariables();

            _configuration = builder.Build();
            return _configuration;
        }

        /// <summary>
        /// Gets a configuration value by key.
        /// </summary>
        public static string? GetValue(string key)
        {
            var config = GetConfiguration();
            return config[key];
        }

        /// <summary>
        /// Gets a configuration section as an IConfigurationSection.
        /// </summary>
        public static IConfigurationSection GetSection(string sectionName)
        {
            var config = GetConfiguration();
            return config.GetSection(sectionName);
        }

        /// <summary>
        /// Gets credentials from environment variables or user-secrets.
        /// Falls back to testdata.json for demo purposes only.
        /// </summary>
        public static (string username, string password) GetCredentials()
        {
            var username = Environment.GetEnvironmentVariable("MCP_USERNAME") 
                ?? GetValue("MCP_USERNAME");
            var password = Environment.GetEnvironmentVariable("MCP_PASSWORD") 
                ?? GetValue("MCP_PASSWORD");

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                throw new InvalidOperationException(
                    "Credentials not found. Set MCP_USERNAME and MCP_PASSWORD environment variables or user-secrets.");
            }

            return (username, password);
        }

        /// <summary>
        /// Gets the base URL for the application.
        /// </summary>
        public static string GetBaseUrl()
        {
            return GetValue("Application:BaseUrl") 
                ?? "http://demandstream.firestreamonline.com/";
        }

        /// <summary>
        /// Gets a selector by section and key.
        /// </summary>
        public static string GetSelector(string section, string key)
        {
            var selectorPath = $"Selectors:{section}:{key}";
            var selector = GetValue(selectorPath);
            if (string.IsNullOrEmpty(selector))
                throw new KeyNotFoundException($"Selector not found at path: {selectorPath}");
            return selector;
        }

        /// <summary>
        /// Gets browser configuration settings.
        /// </summary>
        public static BrowserConfig GetBrowserConfig()
        {
            var section = GetSection("Application:Browser");
            return new BrowserConfig
            {
                BrowserType = section["BrowserType"] ?? "chromium",
                Headless = bool.TryParse(section["Headless"], out var headless) && headless,
                SlowMo = int.TryParse(section["SlowMo"], out var slowMo) ? slowMo : 0,
                Timeout = int.TryParse(section["Timeout"], out var timeout) ? timeout : 30000,
                WaitForNavigation = section["WaitForNavigation"] ?? "networkidle"
            };
        }
    }

    /// <summary>
    /// Browser configuration model.
    /// </summary>
    public class BrowserConfig
    {
        public string BrowserType { get; set; } = "chromium";
        public bool Headless { get; set; } = true;
        public int SlowMo { get; set; } = 0;
        public int Timeout { get; set; } = 30000;
        public string WaitForNavigation { get; set; } = "networkidle";
    }
}
