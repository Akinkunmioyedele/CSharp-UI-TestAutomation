using AventStack.ExtentReports.Gherkin.Model;
using DemoBlazeTestFramework.Pages;
using DemoBlazeUIAutomation.Model;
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
    public class CartSteps
    {

        CartPage _cartPage;
        
      public CartSteps(CartPage cartPage) {
            _cartPage = cartPage;
        
        }



    [When("a user selects the product (.*)")]
        public void WhenAUserSelectsTheProduct(string namedProduct)
        {
            _cartPage.selectProduct(namedProduct);

        }

        [When("a user clicks Add to cart button")]
        public void WhenAUserClicksAddToCartButton()
        {
            Thread.Sleep(2000); // Ideally replace with WebDriverWait
            _cartPage.addToCart();

        }

        [Then("a (.*) alert message should be displayed")]
        public void ThenAAlertMessageShouldBeDisplayed(string alertMessage)
        {
            Thread.Sleep(2000); 
            string actualmessage =  _cartPage.getAlertMessage();
           Assert.IsTrue(actualmessage.Contains(alertMessage), $"Expected alert message to contain '{alertMessage}', but got '{actualmessage}'");
        }

        [Then("a user click on cart link")]
        public void ThenAUserClickOnCartLink()
        {
            _cartPage.navigateToCartPage();
        }


        [Then("a user proceeds to checkout with valid details:")]
        public void ThenAUserProceedsToCheckoutWithValidDetails(DataTable dataTable)
        {
            _cartPage.proceedToCheckout();

            // var details = dataTable.Rows[0];
            var cartDetails = dataTable.CreateSet<CartModel>().First();
            // _loginPage.FillInUserName(tableData.UserName ?? string.Empty);
            _cartPage.fillInCheckoutDetails(cartDetails);

           // _cartPage.fillInCheckoutDetails (tableData.);
            //string name = details["Name"];
            //string country = details["Country"];
            //string city = details["City"];
            //string creditCard = details["CreditCard"];
            //string month = details["Month"];
            //string year = details["Year"];
          //  _cartPage.fillInDetails(name, country, city, creditCard, month, year);
            _cartPage.clickPurchaseButton();

        }

        [Then("the checkout should be successful")]
        //public void ThenTheCheckoutShouldBeSuccessful()
        //{
        //    throw new PendingStepException();
        //}

        [Then("a confirmation message should be displayed containing (.*)")]
        public void ThenAConfirmationMessageShouldBeDisplayedContaining(string alertMessage)
        {
            //string actualmessage = _cartPage.getAlertMessage();
            //Assert.IsTrue(actualmessage.Contains(alertMessage), $"Expected alert message to contain '{alertMessage}', but got '{actualmessage}'");
            string actualmessage = _cartPage.getPurchaseMessage(alertMessage);
           Assert.IsTrue(actualmessage.Contains(alertMessage), $"Expected alert message to contain '{alertMessage}', but got '{actualmessage}'");


        }

        [When("a user deletes the product (.*) from the cart")]
        public void WhenAUserDeletesTheProductFromTheCart(string pronductName)
        {
            _cartPage.DeleteProduct(pronductName);
        }

        [Then("the product (.*) should no longer be displayed in the cart")]
        public void ThenTheProductSamsungGalaxySShouldNoLongerBeDisplayedInTheCart(string productName)
        {
            _cartPage.verifyProductIsDeleted(productName);
        }

        [Then("a user proceeds to checkout with invalid details:")]
        public void ThenAUserProceedsToCheckoutWithInvalidDetails(DataTable Tabledata)
        {
            var checkoutDetails = Tabledata.CreateSet<CartModel>().First();
            _cartPage.proceedToCheckout();
            _cartPage.fillInCheckoutDetails(checkoutDetails);
            _cartPage.clickPurchaseButton();


        }

        //[Then("an error message should be displayed containing (.*)")]
        //public void ThenAnErrorMessageShouldBeDisplayedContaining(string errorMessage)
        //{
            
        //}

        //}

        //[When("a user selects the product Nexus {int}")]
        //public void WhenAUserSelectsTheProductNexus(int p0)
        //{
        //    throw new PendingStepException();
        //}





    }
}
