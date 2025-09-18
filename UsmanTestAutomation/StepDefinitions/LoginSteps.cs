
using DemoBlazeTestFramework.Pages;
using DemoBlazeUIAutomation.Model;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using NUnit.Framework;
using Reqnroll;
using Reqnroll.Assist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoBlazeTestFramework.StepDefinitions
{
    [Binding]
    public class LoginSteps
    {
        LoginPage _loginPage;

        public LoginSteps(LoginPage loginPage)
        {
            _loginPage = loginPage;
        }

        [When("a user click on login link")]
        public void WhenAUserClickOnLoginLink()
        {
            _loginPage.ClickLoginLink();
        }

     
        [When("a user Fill-in Username field with (.*)")]
        public void WhenAUserFill_InUsernameFieldWith(string username)
        {
            _loginPage.FillInUserName(username);
        }

        [When("a user Fill-in Password field with (.*)")]
        public void WhenAUserFill_InPasswordFieldWith(string password)
        {
            _loginPage.FillInPassword(password);
        }


        [When("a user click the Login button")]
        public void WhenAUserClickTheLoginButton()
        {

            _loginPage.ClickLoginButton();
            //String expectedMessage = "Welcome darmolyn";

            //string actualMessage = _loginPage.GetwelcomeMessage();
            //Assert.That(actualMessage, Is.EqualTo(expectedMessage), $"Expected: {expectedMessage}, but got: {actualMessage}");

        }

        [Then("a user must see a (.*) message")]
        public void ThenAUserMustSeeAMessage(String expectedText)
      {
            //String expectedUrl = "https://www.demoblaze.com/index.html4";
            //String actualUrl = _loginPage.GetPageUrl();
            //Assert.AreEqual(expectedUrl, actualUrl);
            Thread.Sleep(2000);
            Assert.IsTrue(_loginPage.VerifyWelcomeMessage(expectedText)); 

        }


        [When("a user fill-in login detail form page with the data below")]
        public void WhenAUserFill_InLoginDetailFormPageWithTheDataBelow(Table table)
        {
            var tableData = table.CreateInstance<LoginModel>();
            _loginPage.FillInUserName(tableData.UserName ?? string.Empty);
            _loginPage.FillInPassword(tableData.Password ?? string.Empty);


            //  _loginPage.FillInUserName(tableData.UserName);
            //_loginPage.FillInPassword(tableData.Password);

        }
       

        [When("a user fills-in a login form page with (.*), (.*)")]
        public void WhenAUserFillsInALoginFormPageWith(string userName, string password)
        {
            _loginPage.FillInUserName(userName);
            _loginPage.FillInPassword(password);
        }

        [Then("a user must see an error message containing (.*)")]
        public void ThenAUserMustSeeAnErrorMessageContaining(string expectedErrorMessage)
        {
            string? actualErrorMessage = _loginPage.GetErrorMessage();
            Assert.IsTrue(actualErrorMessage?.Contains(expectedErrorMessage), $"Expected error message to contain '{expectedErrorMessage}', but actual message was '{actualErrorMessage}'");
        }


    }
}
