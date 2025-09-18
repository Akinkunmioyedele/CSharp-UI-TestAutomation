using OpenQA.Selenium;
using OpenQA.Selenium.IE; // For InternetExplorerOptions and InternetExplorerDriver
using Reqnroll.BoDi;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using System; // For AppDomain

namespace DemoBlazeTestFramework.BrowserFactories
{
    public class InternalExplorerBrowserFactory
    {
        private readonly IObjectContainer objectContainer;

        public string IEDriverPath { get; set; } = AppDomain.CurrentDomain.BaseDirectory;

        public InternalExplorerBrowserFactory(IObjectContainer objectContainer)
        {
            this.objectContainer = objectContainer;
        }

        public IWebDriver Create(IObjectContainer objectContainer)
        {
            new DriverManager().SetUpDriver(new InternetExplorerConfig());
            IWebDriver driver;
            var options = new InternetExplorerOptions
            {
                // This option is commonly used for IE to ignore the browser's zoom level,
                // which can cause issues with element location if not set to 100%.
                IgnoreZoomLevel = true,
                IntroduceInstabilityByIgnoringProtectedModeSettings = true,
                EnableNativeEvents = false
            };

            // Instantiate the InternetExplorerDriver using the driver path, options, and a timeout.
            // Note: The TimeSpan.FromSeconds(0) might be a placeholder or intended to mean no explicit timeout here,
            // relying on default or implicit waits set elsewhere.
            driver = new InternetExplorerDriver(IEDriverPath, options, TimeSpan.FromSeconds(0));

            // Register the WebDriver instance with the IoC container (BoDi)
            objectContainer.RegisterInstanceAs<IWebDriver>(driver);

            return driver;
        }
    }
}

