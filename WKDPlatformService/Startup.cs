using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WKDPlatformService.Constants;
using WKDPlatformService.CRUD;

namespace WKDPlatformService
{
    class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddHttpContextAccessor();
            services.AddDbContextPool<PgEntity>(entity =>
            {
                entity.UseNpgsql(Environment.GetEnvironmentVariable("PGSQL_CONN_STRING"), pgSQLoptions =>
                {
                    pgSQLoptions.EnableRetryOnFailure();
                })
                .EnableDetailedErrors()
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment host)
        {
            app.UseCors(builder =>
            {
                builder.AllowAnyOrigin()
                       .WithOrigins()
                       .WithMethods(HttpConstants.GET, HttpConstants.POST, HttpConstants.PATCH, HttpConstants.OPTIONS);
            });

            app.UseRouting();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
