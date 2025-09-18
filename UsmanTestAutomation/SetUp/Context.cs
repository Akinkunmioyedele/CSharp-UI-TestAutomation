using AventStack.ExtentReports;
using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports.Model;
using DemoBlazeTestFramework.BrowserFactories;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Communication;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.Extensions;
using Reqnroll.BoDi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDriverManager.DriverConfigs.Impl;

namespace DemoBlazeUIAutomation.SetUps
{
    public class Context
    {
        private readonly IObjectContainer objectContainer;
        ChromeBrowserFactory _chromeBrowserFactory;
        FirefoxBrowserFactory _firefoxBrowserFactory;
        InternalExplorerBrowserFactory _internalExplorerBrowserFactory;
        // Private field to hold the IWebDriver instance once created
        public IWebDriver? driver { get; private set; }
        String baseUrl = EnvironmentData.baseUrl;
        String browser = EnvironmentData.browser;

        //String baseUrl = "https://www.demoblaze.com/index.html";
        //String browser = "chrome";

        public Context(
            IObjectContainer objectContainer,
           ChromeBrowserFactory chromeBrowserFactory,
            FirefoxBrowserFactory firefoxBrowserFactory,
            InternalExplorerBrowserFactory internalExplorerBrowserFactory)
        {
            this.objectContainer = objectContainer;
            _chromeBrowserFactory = chromeBrowserFactory;
            _firefoxBrowserFactory = firefoxBrowserFactory;
            _internalExplorerBrowserFactory = internalExplorerBrowserFactory;
        }

        public void LoadDemoblazeApplication()
        {
            // Convert the browser string to lowercase for case-insensitive comparison
            switch (browser.ToLower())
            {
                case "firefox":
                    // Create Firefox driver using the injected factory
                    driver = _firefoxBrowserFactory.Create(objectContainer); // Pass objectContainer if Create method requires it
                    break;
                case "chrome":
                    // Create Chrome driver using the injected factory
                    driver = _chromeBrowserFactory.Create(objectContainer); // Assuming Chrome factory's Create method no longer needs objectContainer
                    break;
                case "ie": // Case for Internet Explorer
                    // Create IE driver using the injected factory
                    driver = _internalExplorerBrowserFactory.Create(objectContainer); // Pass objectContainer if Create method requires it
                    break;
                default:
                    // Default to Chrome if no specific browser is matched
                    driver = _chromeBrowserFactory.Create(objectContainer); // Assuming Chrome factory's Create method no longer needs objectContainer
                    break;
            }


            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            driver.Navigate().GoToUrl(baseUrl);


        }


        //[AfterScenario]
        public void ShutdownDemoBlazeApplication()
        {

            driver?.Quit();

            driver?.Dispose();

        }
    }


}


