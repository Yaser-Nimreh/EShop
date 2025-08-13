using Serilog;
using System.Globalization;

namespace Web.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddWebApi(this IServiceCollection services, IHostBuilder hostBuilder)
    {
        services
            .AddSerilogLogging(hostBuilder)
            .AddSwaggerSupport();

        return services;
    }

    private static IServiceCollection AddSerilogLogging(this IServiceCollection services, IHostBuilder hostBuilder)
    {
        hostBuilder.UseSerilog((context, loggerConfiguration) => loggerConfiguration
            .ReadFrom.Configuration(context.Configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture)
            .WriteTo.File(
                path: "Logs/log.txt",
                rollingInterval: RollingInterval.Day,
                formatProvider: CultureInfo.InvariantCulture));

        return services;
    }

    private static IServiceCollection AddSwaggerSupport(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen();

        return services;
    }

    public static IApplicationBuilder UseWebApi(this IApplicationBuilder app, IWebHostEnvironment environment)
    {
        app.UseSerilogRequestLogging();

        if (environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();

            app.UseSwagger();

            app.UseSwaggerUI();
        }

        return app;
    }
}