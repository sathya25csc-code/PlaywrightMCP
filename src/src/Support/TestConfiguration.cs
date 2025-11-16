using Microsoft.Extensions.Configuration;

namespace DemandstreamAutomation.Support
{
    public class TestConfiguration
    {
        public IConfiguration Configuration { get; }

        public TestConfiguration()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(System.IO.Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.ci.json", optional: true, reloadOnChange: true);

            Configuration = builder.Build();
        }

        public string GetSetting(string key)
        {
            return Configuration[key];
        }
    }
}