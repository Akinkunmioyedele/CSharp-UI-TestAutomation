using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll.BoDi;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
// No direct using for Microsoft.Extensions.DependencyInjection here,
// as the factory itself doesn't directly use IServiceCollection/IServiceProvider for its internal logic.
// The integration happens where the services are configured (e.g., in Program.cs).

namespace DemoBlazeTestFramework.BrowserFactories
{
    public class ChromeBrowserFactory
    {
        public string ChromeDriverPath { get; set; } = AppDomain.CurrentDomain.BaseDirectory;
        public TimeSpan WebDriverTimeout { get; set; } = TimeSpan.FromSeconds(60);
        public bool Incognito { get; set; } = false;
        public bool Headless { get; set; } = true;
        public bool DisableGpu { get; set; } = true;
        public bool NoSandbox { get; set; } = true;
        public bool StartMaximized { get; set; } = true;
        public IEnumerable<string> AdditionalArguments { get; set; } = new List<string>();
        public IDictionary<string, string> AdditionalUserProfilePreferences { get; set; } = new Dictionary<string, string>();
        private readonly IObjectContainer objectContainer;
        private string? DownloadsFolderPath { get; set; } = null;

        // The constructor no longer takes IObjectContainer as it's not directly used here.
        public ChromeBrowserFactory(IObjectContainer objectContainer)
        {
            this.objectContainer = objectContainer;
            // Constructor can be used for any default setup not related to DI container
        }

        /// <summary>
        /// Creates and configures an IWebDriver instance for Chrome.
        /// This method no longer takes an IObjectContainer/IServiceProvider,
        /// as the responsibility of registering the driver is moved to the DI configuration.
        /// </summary>
        /// <returns>An initialized IWebDriver instance.</returns>
        public IWebDriver Create(IObjectContainer objectContainer)
        {
            IWebDriver driver;
            new DriverManager().SetUpDriver(new ChromeConfig());
            var options = new ChromeOptions();
            var arguments = new List<string>();

            if (!string.IsNullOrEmpty(DownloadsFolderPath))
            {
                options.AddUserProfilePreference("download.default_directory", DownloadsFolderPath);
            }

            if (Incognito)
            {
                arguments.Add("--incognito");
            }

            if (StartMaximized)
            {
                arguments.Add("--start-maximized");
            }

            if (Headless)
            {
                arguments.Add("--headless");
            }

            if (DisableGpu)
            {
                arguments.Add("--disable-gpu");
            }

            if (NoSandbox)
            {
                arguments.Add("--no-sandbox");
            }

            if (AdditionalArguments != null)
            {
                arguments = arguments.Union(AdditionalArguments).ToList();
            }

            options.AddArguments(arguments.ToArray());

            if (AdditionalUserProfilePreferences != null && AdditionalUserProfilePreferences.Any())
            {
                foreach (var preference in AdditionalUserProfilePreferences)
                {
                    options.AddUserProfilePreference(preference.Key, preference.Value);
                }
            }

            // Set various ChromeOptions properties
            options.UnhandledPromptBehavior = UnhandledPromptBehavior.Accept;
            options.PageLoadStrategy = PageLoadStrategy.Normal;
            options.SetLoggingPreference(LogType.Browser, LogLevel.All);
            options.LeaveBrowserRunning = false;

            // Create ChromeDriverService
            var chromeDriverService = ChromeDriverService.CreateDefaultService();
            chromeDriverService.HideCommandPromptWindow = true;

            // Instantiate the ChromeDriver using the service, options, and WebDriverTi meout
            driver = new ChromeDriver(chromeDriverService, options, WebDriverTimeout);

            // The registration with the DI container (e.g., IServiceCollection)
            // will now happen in the application's startup code (e.g., Program.cs).
            // This method simply returns the created driver.

            return driver;
        }
    }
}
