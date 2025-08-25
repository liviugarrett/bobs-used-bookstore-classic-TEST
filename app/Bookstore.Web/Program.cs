
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;
using WebOptimizer;

    namespace Bookstore.Web
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add configuration from appsettings.json and environment variables
                builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
                    .AddEnvironmentVariables();

                // Configure connection strings for Entity Framework 6
                string connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection")
                    ?? "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";

                // Store the connection string in configuration for EF6 to use
                builder.Services.AddSingleton<string>(connectionString);

                // EF6 doesn't use the dependency injection container in the same way as EF Core
// The DbContext will be created using the connection string when needed

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews()
                    .AddNewtonsoftJson(options =>
                    {
                        // Configure JSON serialization options if needed
                    });

                // Register areas
                builder.Services.AddMvc()
                    .AddMvcOptions(options =>
                    {
                        // Configure global filters if needed
                    });

                // Add bundling and minification services
                builder.Services.AddWebOptimizer(pipeline =>
                {
                    // Configure bundles here
                });

                // Add application settings from Web.config
                builder.Services.Configure<ClientValidationOptions>(options =>
                {
                    options.Enabled = builder.Configuration.GetValue<bool>("ClientValidationEnabled", true);
                });

                // Add service configurations based on environment
                string environment = builder.Configuration.GetValue<string>("Environment") ?? "Development";
                string authService = builder.Configuration.GetValue<string>("Services/Authentication") ?? "local";
                string dbService = builder.Configuration.GetValue<string>("Services/Database") ?? "local";
                string fileService = builder.Configuration.GetValue<string>("Services/FileService") ?? "local";
                string imageValidationService = builder.Configuration.GetValue<string>("Services/ImageValidationService") ?? "local";
                string loggingService = builder.Configuration.GetValue<string>("Services/LoggingService") ?? "local";

                // Configure services based on environment settings
                if (authService == "aws")
                {
                    // Configure AWS Cognito authentication
                    // Implementation would depend on your authentication requirements
                }

                if (fileService == "aws")
                {
                    // Configure AWS S3 file service
                    // Implementation would depend on your file service requirements
                }

                var app = builder.Build();
                
                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }
                
                app.UseHttpsRedirection();
                app.UseStaticFiles();
                
                // Add WebOptimizer middleware
                app.UseWebOptimizer();

                app.UseRouting();

                app.UseAuthorization();
                
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Register area routes
                app.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // Configure global error handling
                app.UseExceptionHandler(errorApp =>
                {
                    errorApp.Run(async context =>
                    {
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                        var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                        var exception = exceptionHandlerPathFeature?.Error;

                        if (exception != null)
                        {
                            logger.LogError(exception, "Unhandled exception");
                        }

                        await Task.CompletedTask;
                    });
                });

                app.Run();
            }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    // Client validation options class
    public class ClientValidationOptions
    {
        public bool Enabled { get; set; } = true;
    }

    // These classes would typically be in separate files but are included here for migration
    public static class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            // This is now handled in Program.cs via builder.Services.AddMvc().AddMvcOptions
        }
    }

    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            // This is now handled in Program.cs via app.MapControllerRoute
        }
    }

    public static class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            // This is now handled in Program.cs via WebOptimizer
        }
    }

    // Legacy types needed for compatibility
    public class GlobalFilterCollection { }
    public class RouteCollection { }
    public class BundleCollection { }
}