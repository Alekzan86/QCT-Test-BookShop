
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
using System.Configuration;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;
using WebOptimizer;

    namespace Bookstore.Web
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add configuration sources
                builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                builder.Configuration.AddEnvironmentVariables();

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add database connection
                // Configure Entity Framework 6 database connection
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
                if (!string.IsNullOrEmpty(connectionString))
                {
                    // Set the default connection factory for EF6
                    System.Data.Entity.Database.SetInitializer(new System.Data.Entity.CreateDatabaseIfNotExists<DbContext>());
// The actual DbContext will be created when needed using this connection string
                }

                // Configure client-side validation
                builder.Services.AddControllersWithViews()
                    .AddNewtonsoftJson(options =>
                    {
                        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    });

                // Register areas
                builder.Services.AddMvc()
                    .AddMvcOptions(options =>
                    {
                        // Add global filters here if needed
                    });

                // Add bundling services
                builder.Services.AddWebOptimizer();

                // Add custom app settings
                builder.Services.Configure<AppSettings>(builder.Configuration);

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
                
                //Added Middleware
                
                app.UseRouting();

                app.UseAuthorization();

                // Configure routes
                app.UseEndpoints(endpoints =>
                {
                    // Register all areas
                    endpoints.MapControllerRoute(
                        name: "areas",
                        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                    // Default route
                    endpoints.MapControllerRoute(
                        name: "default",
                        pattern: "{controller=Home}/{action=Index}/{id?}");
                });

                // Configure bundling
                app.UseWebOptimizer();

                // Global error handling
                app.Use(async (context, next) =>
                {
                    try
                    {
                        await next();
                    }
                    catch (Exception ex)
                    {
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogError(ex, "An unhandled exception occurred");
                        throw;
                    }
                });


                app.Run();
            }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    // Configuration settings class to hold app settings from web.config
    public class AppSettings
    {
        public string Environment { get; set; }

        public ServiceSettings Services { get; set; }

        public AuthenticationSettings Authentication { get; set; }

        public FileSettings Files { get; set; }

        public class ServiceSettings
        {
            public string Authentication { get; set; }
            public string Database { get; set; }
            public string FileService { get; set; }
            public string ImageValidationService { get; set; }
            public string LoggingService { get; set; }
        }

        public class AuthenticationSettings
        {
            public CognitoSettings Cognito { get; set; }

            public class CognitoSettings
            {
                public string LocalClientId { get; set; }
                public string AppRunnerClientId { get; set; }
                public string MetadataAddress { get; set; }
                public string CognitoDomain { get; set; }
            }
        }

        public class FileSettings
        {
            public string BucketName { get; set; }
            public string CloudFrontDomain { get; set; }
        }
    }

    // These classes would typically be in separate files but are included here for migration purposes
    public static class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            // This is now handled through MVC options in Program.cs
        }
    }

    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            // This is now handled through endpoint routing in Program.cs
        }
    }

    public static class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            // This is now handled through WebOptimizer in Program.cs
        }
    }

    // Compatibility types to support migration
    public class GlobalFilterCollection {}
    public class RouteCollection {}
    public class BundleCollection {}
}