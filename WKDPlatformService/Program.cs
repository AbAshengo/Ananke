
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
            IHostBuilder builder = CreateHostBuilder(args);            

            builder.Build()
            .Run();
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
                })
                .ConfigureServices((hostcontet, services) =>
                {
                    IConfiguration configuration = hostcontet.Configuration;
                    string connString = configuration.GetConnectionString("Host=localhost;Port=5432;Database=WKDlocal;Username=su;")?? "";
                    if (!String.IsNullOrEmpty(connString))
                    {
                        Environment.SetEnvironmentVariable("PGSQL_CONN_STRING", connString);
                    }

                    Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Development");
                    Environment.SetEnvironmentVariable("ACTIVEMQ_CONN_STRING", "tcp://localhost:61616");
                });
    }
}
