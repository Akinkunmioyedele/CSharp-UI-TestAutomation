using AngleSharp.Text;
using DemoBlazeTestFramework.SetUp;
using Io.Cucumber.Messages.Types;
using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium.Support.UI;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoBlazeUIAutomation.Pages
{
    public class CategoryPage
    {
        private readonly IWebDriver _driver;

        public CategoryPage(IWebDriver driver)

        {
            _driver = driver;

        }
        By laptopsCategoryLink = By.XPath("//div[@class='list-group']/a[3]");
        By phonesCategoryLink = By.XPath("//div[@class='list-group']/a[2]");
        By phoneLists = By.CssSelector("#tbodyid .card");
        By productTitles = By.XPath("//a[@class='hrefch']");
        By MonitorsCategoryLink = By.XPath("//div[@class='list-group']/a[4]");



        public void ClickLaptopsCategoryLink(string laptopsCategoryData)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

            var laptopsCategory = wait.Until(ExpectedConditions.ElementToBeClickable(laptopsCategoryLink));
            laptopsCategory.Click();
        }

        public void ClickPhonesCategoryLink(string phonesCategoryData)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

            var PhonesCategory = wait.Until(ExpectedConditions.ElementToBeClickable(phonesCategoryLink));
            PhonesCategory.Click();
            //  _driver.Click(phonesCategoryLink);
        }

       

        public void GetDisplayedPhoneNames(string phoneData)
        {
            // Click the phones category link to filter the products.
            // _driver.FindElement(phonesCategoryLink).Click();
            var expectedPhones = new List<string> { "Samsung galaxy s6", "Nokia lumia 1520", "Nexus 6", "Samsung galaxy s7",
            "Iphone 6 32gb", "Sony xperia z5", "HTC One M9" };
            Thread.Sleep(2000);


            var actualProductsLists = _driver.FindElements(productTitles);
            var actualPhones = actualProductsLists.Select(e => e.Text.Trim()).ToList();
            // Assert that the actual product names match the expected names.
            //CollectionAssert.AreEquivalent(expectedPhones, actualPhones, "The displayed phone list does not match the expected list.");


            for (int i = 0; i < expectedPhones.Count; i++)
            {
                Assert.AreEqual(expectedPhones[i], actualPhones[i],
                    $"Mismatch at index {i}: expected '{expectedPhones[i]}', but got '{actualPhones[i]}'");
            }

            // ✅ Alternative: compare entire lists at once (order matters)
            CollectionAssert.AreEqual(expectedPhones, actualPhones, "Product lists do not match");
        }
       
        public void verifylaptopsCategoryProducts(string laptopData)
        {
            var expectedlaptops = new List<string> { "Sony vaio i5", "Sony vaio i7", "MacBook air", "Dell i7 8gb", "2017 Dell 15.6 Inch", "MacBook Pro", };
            Thread.Sleep(2000);
            var actualProductsLists = _driver.FindElements(productTitles);
            var actuallaptops = actualProductsLists.Select(e => e.Text.Trim()).ToList();
            for (int i = 0; i < expectedlaptops.Count; i++)
            {
                CollectionAssert.AreEquivalent(expectedlaptops, actuallaptops, "The displayed phone list does not match the expected list.");

            }
            // Assert that the actual product names match the expected names.
        }


        public void SelectProductByName(string productName)
        {

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
           // var products = wait.Until(ExpectedConditions.ElementToBe;

            Thread.Sleep(2500);
            var products = _driver.FindElements(productTitles);
            foreach (var product in products)
            {
                if (product.Text.Equals(productName, StringComparison.OrdinalIgnoreCase))
                {
                    product.Click();
                    return; // Exit the method after clicking the product.
                }
            }
            throw new NoSuchElementException($"Product with name '{productName}' not found.");
        }

        
        public void ClickMonitorsCategoryLink(string MonitorsCategoryData)
        {
            Thread.Sleep(200);

            _driver.Click(MonitorsCategoryLink);
        }

        public void verifyMonitorsCategoryProducts(string monitorData)
        {
            var expectedMonitors = new List<string> { "Apple monitor 24", "ASUS Full HD" };
            Thread.Sleep(2000);
            var actualProductsLists = _driver.FindElements(productTitles);
            var actuallaptops = actualProductsLists.Select(e => e.Text.Trim()).ToList();
            for (int i = 0; i < expectedMonitors.Count; i++)
            {
                CollectionAssert.AreEquivalent(expectedMonitors, actuallaptops, "The displayed phone list does not match the expected list.");

            }
        }






    }
}
