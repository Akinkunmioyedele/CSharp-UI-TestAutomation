using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoBlazeTestFramework.SetUp;


namespace DemoBlazeTestFramework.Pages
{
    public class LoginPage

    {
        //We will use constructor dependency injection to create an object of context class

        private readonly IWebDriver _driver;
        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        By loginLink = By.CssSelector("#login2");
        By userNameField = By.Id("loginusername");
        By passwordField = By.Id("loginpassword");
        By loginButton = By.XPath("//*[@id='logInModal']/div/div/div[3]/button[2]");
        By welcomeMessage = By.XPath("//*[@id='nameofuser']");





        public void ClickLoginLink()
        {
            //  _driver.FindElement(loginLink).Click();
            _driver.Click(loginLink);
        }
        public void FillInUserName(String UserNameData)
        {
            // _driver.FindElement(userNameField).SendKeys(UserNameData);
            _driver.WaitForElementToBeVisible(userNameField, 10); // <-- Add this line
            _driver.ClearAndSendKeys(userNameField, UserNameData);
        }

        public void FillInPassword(String passwordData)
        {
            //   _driver.FindElement(passwordField).SendKeys(passwordData);
            _driver.SendKeys(passwordField, passwordData);
        }
        public void ClickLoginButton()
        {
            _driver.FindElement(loginButton).Click();
            // _driver.Click(loginButton);

        }

        public String GetPageUrl()
        {

            return _driver.GetUrl();


            //  return _driver.GetElementText(welcomeMessage);
        }
        public bool VerifyWelcomeMessage(String welcomeUsermessage)
        {
            //  return _driver.GetUrl();
            var message = _driver.FindElement(welcjh
                omeMessage);
            var messageExist = message.Text.Contains(welcomeUsermessage);

            return (messageExist);
        }
        public string? GetErrorMessage()
        {
            try
            {
                // Switch to the alert, get the text, and then accept it.
                IAlert alert = _driver.SwitchTo().Alert();
                string alertText = alert.Text ?? string.Empty;
                alert.Accept();
                return alertText;
            }
            catch (NoAlertPresentException)
            {
                // If there's no alert, it means the test failed to trigger one.
                return "No alert was present.";
            }
        }


    }
}
