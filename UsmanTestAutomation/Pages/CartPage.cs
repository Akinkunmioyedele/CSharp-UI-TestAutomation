using DemoBlazeTestFramework.SetUp;
using DemoBlazeUIAutomation.Model;
using Io.Cucumber.Messages.Types;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoBlazeUIAutomation.Pages
{
    public class CartPage
    {

        private readonly IWebDriver _driver;
        public CartPage(IWebDriver driver)

        {
            _driver = driver;
        }

        By cartPageLink = By.Id("cartur");
        By name = By.Id("name");
        By country = By.Id("country");
        By city = By.Id("city");
        By creditCard = By.Id("card");
        By month = By.Id("month");
        By year = By.Id("year");
        By purchaseButton = By.XPath("//button[text()='Purchase']");
        By placeOrderButton = By.CssSelector("button[data-target='#orderModal']");
        By addToCartButton = By.CssSelector("a[class='btn btn-success btn-lg']");
        By productTitles = By.XPath("//a[@class='hrefch']");
        By purchasedmessage = By.XPath("/html/body/div[10]/h2");
        By deleteLink = By.XPath("//*[@id='tbodyid']/tr[1]/td[4]/a");
        By tableRows = By.CssSelector("#tbodyid tr");

        public void selectProduct(string laptopName)
        {
            Thread.Sleep(2000);
            var actualProductsLists = _driver.FindElements(productTitles);



            foreach (var product in actualProductsLists)
            {
                if (product.Text.Equals(laptopName, StringComparison.OrdinalIgnoreCase))
                {
                    product.Click();
                    break; // Exit loop after clicking the matching product
                }
            }




          
        }
        public void addToCart()
        {

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));

            var cartButton = wait.Until(ExpectedConditions.ElementToBeClickable(addToCartButton));
            cartButton.Click();


        }

        public void navigateToCartPage()
        {
            Thread.Sleep(2000);
           // _driver.FindElement(cartPageLink).Click();
            _driver.Click(cartPageLink);
        }

        public String getAlertMessage()
        {

            try
            {
                // Switch to the alert, get the text, and then accept it.
                IAlert alert = _driver.SwitchTo().Alert();
                string alertText = alert.Text ?? string.Empty;
                alert.Accept();
                return alertText;

             //   _driver.HandleAlert();
            }
            catch (NoAlertPresentException)
            {
                // If there's no alert, it means the test failed to trigger one.
                return "No alert was present.";
            }

        }

        public void proceedToCheckout()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));

            var orderButton = wait.Until(ExpectedConditions.ElementToBeClickable(placeOrderButton));
            orderButton.Click();


        }
        public void fillInCheckoutDetails(CartModel cart)
        {
            // _driver.FindElement(name).SendKeys(cart.Name ?? string.Empty);
            // _driver.FindElement(country).SendKeys(cart.Country ?? string.Empty);
            //_driver.FindElement(city).SendKeys(cart.City ?? string.Empty);
            //_driver.FindElement(creditCard).SendKeys(cart.CreditCard ?? string.Empty);
            //_driver.FindElement(month).SendKeys(cart.Month ?? string.Empty);
            //_driver.FindElement(year).SendKeys(cart.Year ?? string.Empty);


            //This is another way to write the above using webdriver extension method
            _driver.SendKeys(name, cart.Name ?? string.Empty);
            _driver.SendKeys(country, cart.City ?? string.Empty);
            _driver.SendKeys(city, cart.City ?? string.Empty);
            _driver.SendKeys(creditCard, cart.CreditCard ?? string.Empty);
            _driver.SendKeys(month, cart.Month ?? string.Empty);
            _driver.SendKeys(year, cart.Year ?? string.Empty);


        }

        public void clickPurchaseButton()
        {
            //_driver.FindElement(purchaseButton).Click();


            //This is another way to write the above using webdriver extension method

            _driver.Click(purchaseButton);
        }
        public String getPurchaseMessage(string message)
        {
            //Thread.Sleep(2000);

            //return _driver.FindElement(purchasedmessage).Text;

            //This is another way to write the above using webdriver extension method

            return _driver.GetElementText(purchasedmessage);

        }

      
        public void DeleteProduct(string productName)
        {
            var rows = _driver.FindElements(tableRows);
            foreach (var row in rows)
            {
                if (row.Text.Contains(productName, StringComparison.OrdinalIgnoreCase))
                {
                    var deleteProduct = row.FindElement(deleteLink);
                    deleteProduct.Click();
                    break;
                }
            }
        }

        public bool verifyProductIsDeleted(string productName)
        {
            var rows = _driver.FindElements(tableRows);
            return rows.Any(row => row.Text.Contains(productName, StringComparison.OrdinalIgnoreCase));
        }

    }
}