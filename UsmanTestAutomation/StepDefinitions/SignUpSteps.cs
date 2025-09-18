using DemoBlazeUIAutomation.Pages;
using NUnit.Framework;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoBlazeUIAutomation.StepDefinitions
{

    [Binding]
    public class SignUpSteps
    {
        SignUpPage _signUpPage;
        public SignUpSteps(SignUpPage signUpPage)
        {
            _signUpPage = signUpPage;
        }

        [When("a user click the signup link")]
        public void WhenAUserClickTheSignupLink()
        {
            _signUpPage.ClickSignUpLink();
        }

        [When("a user enter (.*) and (.*)")]
        public void WhenAUserEnterNewuserAndNewpass(string UserName, string Password)
        {

            if (UserName.Equals("newuser"))
            {
                UserName = $"user_{Guid.NewGuid().ToString("N")}";
            }
            _signUpPage.FillInUserName(UserName);
            _signUpPage.FillInPassword(Password);
        }

        [When("a user click the Signup button")]
        public void WhenAUserClickTheSignupButton()
        {
            _signUpPage.ClickSignUpButton();
        }


       

        [Then("a user must see an alert containing (.*) of the signup process")]
        public void ThenAUserMustSeeAnAlertContainingSignUpSuccessful_OfTheSignupProcess(String expectedMessages)
        {
            string? actualoutcome = _signUpPage.GetAlertText();
           //Assert.IsTrue(actualoutcome?.Contains(expectedMessages), $"Expected error message to contain '{expectedMessages}', but actual message was '{actualoutcome}'");

            switch (expectedMessages)
            {
                case "Sign up successful.":
                    Assert.That(actualoutcome, Is.EqualTo(expectedMessages), $"Expected: {expectedMessages}, but got: {actualoutcome}");
                    break;

                case "This user already exist.":
                case "Please fill out Username and Password.":
                    Assert.IsTrue(actualoutcome?.Contains(expectedMessages), $"Expected error message to contain '{expectedMessages}', but actual message was '{actualoutcome}'");
                    break;

                default:
                    Assert.Fail($"Unexpected alert message: {actualoutcome}");
                    break;
            }

            //Assert.That(actualoutcome, Is.EqualTo(expectedMessages), $"Expected: {expectedMessages}, but got: {actualoutcome}");

        }


    }
}
