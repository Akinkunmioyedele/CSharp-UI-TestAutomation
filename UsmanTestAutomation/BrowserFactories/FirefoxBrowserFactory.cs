using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using Reqnroll.BoDi;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using System; // For TimeSpan and AppDomain

namespace DemoBlazeTestFramework.BrowserFactories
{
    public class FirefoxBrowserFactory
    {
        private readonly IObjectContainer objectContainer;

        public string GeckoDriverPath { get; set; } = AppDomain.CurrentDomain.BaseDirectory;
        public TimeSpan WebDriverTimeout { get; set; } = TimeSpan.FromSeconds(60);
        public bool Headless { get; set; } = false;

        public FirefoxBrowserFactory(IObjectContainer objectContainer)
        {
            this.objectContainer = objectContainer;
        }

        public IWebDriver Create(IObjectContainer objectContainer)
        {
            IWebDriver driver;
            new DriverManager().SetUpDriver(new FirefoxConfig());

            var firefoxOptions = new FirefoxOptions();

            // Configure FirefoxProfile (e.g., to delete after use)
            firefoxOptions.Profile = new FirefoxProfile
            {
                DeleteAfterUse = true // This ensures the temporary profile created for the test is deleted afterwards
            };

            if (Headless)
            {
                firefoxOptions.AddArguments("--headless");
            }

           
            var firefoxDriverService = FirefoxDriverService.CreateDefaultService();

            // Instantiate the FirefoxDriver using the service, options, and WebDriverTimeout
            driver = new FirefoxDriver(firefoxDriverService, firefoxOptions, WebDriverTimeout);

            // Maximize the browser window
            driver.Manage().Window.Maximize();

            // Register the WebDriver instance with the IoC container (BoDi)
            objectContainer.RegisterInstanceAs<IWebDriver>(driver);

            return driver;
        }
    }
}
