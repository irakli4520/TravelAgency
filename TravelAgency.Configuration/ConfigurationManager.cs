using Microsoft.Extensions.Configuration;

namespace TravelAgency.Configuration;

public static class ConfigurationManager
{
    public static IConfiguration Configuration { get; set; }

    static ConfigurationManager()
    {
        Configuration = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("/Users/irakli/RiderProjects/TravelAgency/TravelAgency.Configuration/AppSettings.json", optional: false)
            .Build();
    }
}