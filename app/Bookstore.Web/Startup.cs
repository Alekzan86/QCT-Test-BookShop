using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using System.IO;
using Autofac;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            try
            {
                var config = new LoggingConfiguration();

                // Add console target
                var consoleTarget = new ConsoleTarget("console")
                {
                    Layout = "${longdate}|${level:uppercase=true}|${logger}|${message} ${exception:format=tostring}"
                };
                config.AddTarget(consoleTarget);
                config.AddRuleForAllLevels(consoleTarget);

                // Add file target
                var fileTarget = new FileTarget("file")
                {
                    FileName = Path.Combine("logs", "bookstore-${shortdate}.log"),
                    Layout = "${longdate}|${level:uppercase=true}|${logger}|${message} ${exception:format=tostring}"
                };
                config.AddTarget(fileTarget);
                config.AddRuleForAllLevels(fileTarget);

                // Apply configuration
                LogManager.Configuration = config;

                // Initialize AWS logging if needed
                // This avoids direct namespace references that might cause issues
                InitializeAwsLogging();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring logging: {ex.Message}");
            }
        }

        private static void InitializeAwsLogging()
        {
            try
            {
                // AWS logging will be initialized here if needed
                // This approach avoids direct namespace conflicts
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing AWS logging: {ex.Message}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            try
            {
                // Configuration setup logic
                // This could include loading app settings, environment variables, etc.
                Console.WriteLine("Configuring application settings...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring application settings: {ex.Message}");
            }
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                // Configure dependency injection
                var builder = new ContainerBuilder();

                // Register services
                // builder.RegisterType<YourService>().As<IYourService>();

                // Build container
                var container = builder.Build();

                // Set the dependency resolver
                app.UseAutofacMiddleware(container);

                Console.WriteLine("Dependency injection configured successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring dependency injection: {ex.Message}");
            }
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            try
            {
                // Authentication configuration logic
                Console.WriteLine("Configuring authentication...");

                // Example: Configure cookie authentication
                // app.UseCookieAuthentication(new CookieAuthenticationOptions { ... });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring authentication: {ex.Message}");
            }
        }
    }

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}