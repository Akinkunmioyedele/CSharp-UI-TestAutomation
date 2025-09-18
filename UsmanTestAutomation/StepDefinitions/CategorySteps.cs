using AventStack.ExtentReports.Model;
using DemoBlazeUIAutomation.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoBlazeUIAutomation.StepDefinitions
{
    [Binding]
    public class CategorySteps
    {
        CategoryPage _categoryPage;
        public CategorySteps( CategoryPage categoryPage) {
            _categoryPage = categoryPage;
        
        }
       

        [When("a user clicks the (.*) category link")]
        public void WhenAUserClicksThePhonesCategoryLink(String category)
        {
           
            {
                Thread.Sleep(2000); // Ideally replace with WebDriverWait
                switch (category.ToLower())
                {
                    case "phones":
                        _categoryPage.ClickPhonesCategoryLink(category);
                        break;

                    case "laptops":
                        _categoryPage.ClickLaptopsCategoryLink(category);
                        break;

                    case "monitors":
                        _categoryPage.ClickMonitorsCategoryLink(category);
                        break;

                    default:
                        throw new ArgumentException($"Unknown category: {category}");
                }
            }
        }

        [Then("a user verifies the product displayed are of only (.*) category")]
        public void ThenAUserVerifiesTheProductDisplayedAreOfOnlyPhonesCategory(string expecteddata)
        {
            Thread.Sleep(2000); // Better: wait for products to load

            switch (expecteddata.ToLower())
            {
                case "phones":
                    _categoryPage.GetDisplayedPhoneNames(expecteddata);
                    break;

                case "laptops":
                    _categoryPage.verifylaptopsCategoryProducts(expecteddata);
                    break;

                case "monitors":
                    _categoryPage.verifyMonitorsCategoryProducts(expecteddata);
                    break;

                default:
                    throw new ArgumentException($"Unknown category: {expecteddata}");
            }
        }


    }
}
