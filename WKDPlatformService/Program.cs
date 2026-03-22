
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;

namespace WKDPlatformService
{
    class Program
    {
        string basedir = AppContext.BaseDirectory;

        static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
             Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration(app =>
                {
                    string settings = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

                    if (File.Exists(settings))
                    {
                        app.AddJsonFile(settings, optional: false, reloadOnChange: true);
                    }
                })
                .ConfigureWebHostDefaults(webHostBuilder =>
                {
                    webHostBuilder.UseStartup<Startup>();
                    webHostBuilder.ConfigureKestrel((context, options) =>
                    {
                       
                    });
                });
    }
}
