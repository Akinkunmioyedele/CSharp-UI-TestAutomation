using DemoBlazeTestFramework.SetUp;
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
    public class SignUpPage
    {

        private readonly IWebDriver _driver;
        public SignUpPage(IWebDriver driver)
        {
            _driver = driver;
        }

        By signUpLink = By.CssSelector("#signin2");
        By userNameField = By.Id("sign-username");
        By passwordField = By.Id("sign-password");
        By signUpButton = By.XPath("//*[@id='signInModal']/div/div/div[3]/button[2]");
        //By signUpSuccessfulMessage = By.XPath("/html/body/div[10]/div/div[7]/div");
        public void ClickSignUpLink()
        {
            _driver.Click(signUpLink);
        }
        public void FillInUserName(String UserNameData)
        {
            _driver.WaitForElementToBeVisible(userNameField, 10); // <-- Add this line
            _driver.ClearAndSendKeys(userNameField, UserNameData);
        }
        public void FillInPassword(String passwordData)
        {
            _driver.SendKeys(passwordField, passwordData);
        }
        public void ClickSignUpButton()
        {
            _driver.Click(signUpButton);
        }
        public String? GetAlertText()
        {


            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            try
            {
                // Wait for the alert to be present
                IAlert alert = wait.Until(ExpectedConditions.AlertIsPresent());
                string alertText = alert.Text ?? string.Empty;
                alert.Accept();
                return alertText;
            }
            catch (NoAlertPresentException)
            {
                // If no alert appears within the time frame, return null
                return null;
            }

        }
    }
}
