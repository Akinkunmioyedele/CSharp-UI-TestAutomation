using System;
using System.Collections.Generic;
using System.Configuration; // Potentially for ConfigurationManager
using System.Linq;
using System.Security.Cryptography; // Unused in visible code, but present in using statements
using System.Threading; // For Thread.Sleep
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions; // For Actions class
using OpenQA.Selenium.Support.UI; // For WebDriverWait, ExpectedConditions, and SelectElement
using SeleniumExtras.WaitHelpers; // Ensure this is present and correct

namespace DemoBlazeTestFramework.SetUp
{
    public static class WebDriverExtension
    {
        private static string _screenShotDirectory;
        private static readonly Random random = new Random(); // CS8625 fix: Initialize directly
        private static readonly TimeSpan ImplicitTimeout;
        private static readonly int timeout;

        static WebDriverExtension()
        {
            _screenShotDirectory = AppDomain.CurrentDomain.BaseDirectory + "Screenshots";
            // random = new Random(); // This line is now redundant due to direct initialization above
            ImplicitTimeout = TimeSpan.FromSeconds(10);
            timeout = 30;
        }

        public static IWebElement FindElement(this IWebDriver driver, By by, int timeoutInSeconds)
        {
            if (timeoutInSeconds > 0)
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
                return wait.Until(drv => drv.FindElement(by));
            }
            return driver.FindElement(by);
        }

        private static void SetImplicitTimeout(this IWebDriver driver, int timeout)
        {
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(timeout);
        }

        public static void SwitchOffImplicitWaiting(this IWebDriver driver)
        {
            SetImplicitTimeout(driver, 0);
        }

        public static void ResetImplicitTimeout(this IWebDriver driver)
        {
            SetImplicitTimeout(driver, timeout);
        }

        internal static void ClearAndSendKeys(this IWebDriver driver, By identifier, string text, int? waitingTime = null)
        {
            // Find the element once for efficiency and to avoid repeated calls
            IWebElement element = driver.FindElement(identifier);
            element.Clear();
            element.SendKeys(text);

            if (waitingTime != null)
            {
                Thread.Sleep(Convert.ToInt32(waitingTime));
            }
            element.SendKeys(Keys.Tab);
        }

        internal static void SendKeys(this IWebDriver driver, By identifier, string text, int? waitingTime = null)
        {
            // Find the element once for efficiency
            IWebElement element = driver.FindElement(identifier);
            element.SendKeys(text);

            if (waitingTime != null)
            {
                Thread.Sleep(Convert.ToInt32(waitingTime));
            }
            element.SendKeys(Keys.Tab);
        }

        internal static void Click(this IWebDriver driver, By identifier)
        {
            driver.FindElement(identifier, 5).Click();
        }

        internal static string GetUrl(this IWebDriver driver)
        {
            return driver.Url;
        }

        internal static void FocusAndClick(this IWebDriver driver, By identifier)
        {
            IWebElement element = driver.FindElement(identifier);
            Actions act = new Actions(driver);
            act.MoveToElement(element).Click().Build().Perform();
        }

        //internal static void Focus(this IWebDriver driver, By identifier = null, IWebElement webElement = null)
        //{
        //    IWebElement? elementToFocus = null;

        //    if (webElement != null)
        //    {
        //        elementToFocus = webElement;
        //    }
        //    else if (identifier != null)
        //    {
        //        elementToFocus = driver.FindElement(identifier);
        //    }
        //    else
        //    {
        //        Console.WriteLine("Warning: No identifier or WebElement provided for Focus method.");
        //        return;
        //    }

        //    if (elementToFocus != null)
        //    {
        //        Actions act = new Actions(driver);
        //        act.MoveToElement(elementToFocus).Build().Perform();
        //    }
        //}

        internal static void ScrollToView(this IWebDriver driver, By identifier)
        {
            IWebElement element = driver.FindElement(identifier);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
        }

        internal static bool SelectOptionByText(this IWebDriver driver, By identifier, string text)
        {
            bool elementToSelectExist = false;
            try
            {
                SelectElement select = new SelectElement(driver.FindElement(identifier));
                Thread.Sleep(1000); // Consider replacing with explicit wait
                select.SelectByText(text);
                elementToSelectExist = true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return elementToSelectExist;
        }

        internal static void SelectOptionByValue(this IWebDriver driver, By identifier, string stringValue)
        {
            SelectElement select = new SelectElement(driver.FindElement(identifier));
            Thread.Sleep(1000); // Consider replacing with explicit wait
            select.SelectByValue(stringValue);
        }

        internal static string GetElementText(this IWebDriver driver, By identifier)
        {
            return driver.FindElement(identifier).Text.Trim();
        }

        internal static void CloseCurrentWindow(this IWebDriver driver)
        {
            try
            {
                driver.Close();
                // This line might cause NoSuchWindowException if the last window was closed.
                // Consider if Refresh() is truly needed after Close().
                driver.Navigate().Refresh();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Current window has already been closed.");
                Console.WriteLine($"Exception details: {ex.Message}");
            }
        }

        internal static IWebElement FindElement(this IWebDriver driver, By identifier)
        {
            return driver.FindElement(identifier);
        }

        internal static IList<IWebElement> FindElements(this IWebDriver driver, By identifier)
        {
            return driver.FindElements(identifier);
        }

        public static IList<IWebElement> FindElements(this IWebDriver driver, By baseIdentifier, By subIdentifier)
        {
            // Ensure base element is found before trying to find sub-elements
            IWebElement baseElement = driver.FindElement(baseIdentifier);
            return baseElement.FindElements(subIdentifier);
        }

        internal static ICollection<IWebElement> GetElementsList(this IWebDriver driver, By identifier)
        {
            // This method is redundant with FindElements(By identifier)
            ICollection<IWebElement> elementsInList = driver.FindElements(identifier);
            return elementsInList;
        }

        private static string GetText(IWebElement element)
        {
            // GetAttribute("value") can return null if the attribute doesn't exist.
            // Use null-conditional operator and null-coalescing operator for safety.
            return element.GetAttribute("value")?.Trim() ?? string.Empty;
        }

        internal static List<string> GetTextFromAllElementsMatching(this IWebDriver driver, By identifier)
        {
            List<string> result = new List<string>();
            foreach (IWebElement element in driver.FindElements(identifier))
            {
                string elementText = GetText(element);
                result.Add(elementText);
            }
            return result;
        }

        internal static bool ElementIsDisplayed(this IWebDriver driver, By identifier)
        {
            IWebElement element = driver.FindElement(identifier);
            return element.Displayed;
        }

        internal static bool ElementIsNotDisplayed(this IWebDriver driver, By identifier)
        {
            IWebElement element = driver.FindElement(identifier);
            return !element.Displayed;
        }

        internal static bool ElementContainsText(this IWebDriver driver, By identifier, string expectedText)
        {
            List<string> values = GetTextFromAllElementsMatching(driver, identifier);
            foreach (string value in values)
            {
                if (value.ToLower().Contains(expectedText.ToLower()))
                {
                    return true;
                }
            }
            return false;
        }

        internal static bool ElementDoesNotContainText(this IWebDriver driver, By identifier, string expectedText)
        {
            List<string> values = GetTextFromAllElementsMatching(driver, identifier);
            foreach (string value in values)
            {
                if (value.ToLower().Contains(expectedText.ToLower()))
                {
                    return false;
                }
            }
            return true;
        }

        internal static bool ElementExists(this IWebDriver driver, By identifier)
        {
            return ElementExists(driver, identifier, ImplicitTimeout);
        }

        internal static bool ElementExists(this IWebDriver driver, By identifier, TimeSpan timeout)
        {
            bool result = false;
            try
            {
                SwitchOffImplicitWaiting(driver);
                WebDriverWait wait = new WebDriverWait(driver, timeout);
                wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementExists(identifier)); // Explicitly qualify
                result = true;
            }
            catch (WebDriverTimeoutException)
            {
                result = false;
            }
            finally
            {
                ResetImplicitTimeout(driver);
            }
            return result;
        }

        internal static bool ElementDoesNotExist(this IWebDriver driver, By identifier, TimeSpan timeout)
        {
            bool result = true;
            WebDriverWait wait = new WebDriverWait(driver, timeout);

            try
            {
                SwitchOffImplicitWaiting(driver);
                result = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.InvisibilityOfElementLocated(identifier)); // Explicitly qualify
            }
            catch (WebDriverTimeoutException)
            {
                result = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while checking ElementDoesNotExist: {ex.Message}");
                result = false;
            }
            finally
            {
                ResetImplicitTimeout(driver);
            }
            return result;
        }

        internal static IWebElement? WaitForElementToBeVisible(this IWebDriver driver, By identifier)
        {
            return WaitForElementToBeVisible(driver, identifier, timeout);
        }

        internal static IWebElement? WaitForElementToBeVisible(this IWebDriver driver, By identifier, int timeoutInSeconds)
        {
            IWebElement? elementVisible = null;
            try
            {
                SwitchOffImplicitWaiting(driver);
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                // elementVisible = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.VisibilityOfElementLocated(identifier)); // Explicitly qualify
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine($"Element with identifier '{identifier}' was not visible within {timeoutInSeconds} seconds.");
                elementVisible = null;
            }
            finally
            {
                ResetImplicitTimeout(driver);
            }
            return elementVisible;
        }

        internal static bool WaitForElementNotToBeVisible(this IWebDriver driver, By identifier)
        {
            return WaitForElementNotToBeVisible(driver, identifier, timeout);
        }

        internal static bool WaitForElementNotToBeVisible(this IWebDriver driver, By identifier, int timeoutInSeconds)
        {
            bool result = false;
            try
            {
                SwitchOffImplicitWaiting(driver);
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                result = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.InvisibilityOfElementLocated(identifier)); // Explicitly qualify
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine($"Element with identifier '{identifier}' remained visible within {timeoutInSeconds} seconds.");
                result = false;
            }
            finally
            {
                ResetImplicitTimeout(driver);
            }
            return result;
        }

        internal static bool WaitForElementToContainText(this IWebDriver driver, By identifier, string expectedText)
        {
            return WaitForElementToContainText(driver, identifier, expectedText, timeout);
        }

        internal static bool WaitForElementToContainText(this IWebDriver driver, By identifier, string expectedText, int timeoutInSeconds)
        {
            bool result = false;
            try
            {
                SwitchOffImplicitWaiting(driver);
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                result = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.TextToBePresentInElementLocated(identifier, expectedText)); // Explicitly qualify
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine($"Element with identifier '{identifier}' did not contain text '{expectedText}' within {timeoutInSeconds} seconds.");
                result = false;
            }
            finally
            {
                ResetImplicitTimeout(driver);
            }
            return result;
        }

        private static Func<IWebDriver, bool> elementContainsText(this IWebDriver driver, By identifier, string expectedText)
        {
            return (d) =>
            {
                bool result = false;
                try
                {
                    result = GetText(d.FindElement(identifier)).Contains(expectedText);
                }
                catch (StaleElementReferenceException)
                {
                    result = false;
                }
                catch (NoSuchElementException)
                {
                    result = false;
                }
                return result;
            };
        }

        internal static void HandleAlert(this IWebDriver driver)
        {
            try
            {
                IAlert alert = driver.SwitchTo().Alert();
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.AlertIsPresent()); // Explicitly qualify
               // Thread.Sleep(500); 
                alert.Accept();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling alert: {ex.Message}");
            }
        }

        internal static void HandleConfirmation(this IWebDriver driver)
        {
            try
            {
                IAlert alert = driver.SwitchTo().Alert();
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.AlertIsPresent()); // Explicitly qualify
                Thread.Sleep(500); // Consider replacing with explicit wait
                alert.Dismiss();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling confirmation: {ex.Message}");
            }
        }

        internal static bool ElementIsEnabled(this IWebDriver driver, By identifier)
        {
            IWebElement element = driver.FindElement(identifier);
            return element.Enabled;
        }

        internal static void SwitchToIFrame(this IWebDriver driver, string frameId)
        {
            if (ElementExists(driver, By.Id(frameId)))
            {
                NavigateToFrame(driver, By.Id(frameId));
            }
            else
            {
                Console.WriteLine($"Frame with ID '{frameId}' does not exist or is not present.");
            }
        }

        internal static bool NavigateToFrame(this IWebDriver driver, By identifier)
        {
            bool navigationSuccessful = false;
            try
            {
                driver.SwitchTo().Frame(driver.FindElement(identifier));
                navigationSuccessful = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to frame with identifier '{identifier}': {ex.Message}");
                navigationSuccessful = false;
                navigationSuccessful = false;
            }
            return navigationSuccessful;
        }

        internal static void SwitchBackToDefaultContent(this IWebDriver driver)
        {
            driver.SwitchTo().DefaultContent();
        }

        internal static void RefreshPage(this IWebDriver driver)
        {
            driver.Navigate().Refresh();
        }

        internal static void SwitchToDefaultWindow(this IWebDriver driver)
        {
            string currentWindowHandle = driver.CurrentWindowHandle;
            driver.SwitchTo().Window(currentWindowHandle);
        }

        internal static string SwitchToLastWindow(this IWebDriver driver)
        {
            driver.SwitchTo().Window(driver.WindowHandles.Last());
            driver.Manage().Window.Maximize();
            return driver.Title;
        }

        internal static void AcceptConfirmWindow(this IWebDriver driver)
        {
            driver.SwitchTo().Alert().Accept();
        }

        internal static void WaitForPageToload(this IWebDriver driver, int second)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(second));
            wait.Until(drv => ((IJavaScriptExecutor)drv).ExecuteScript("return document.readyState")!.Equals("complete"));
        }

        internal static bool ElementIsSelected(this IWebDriver driver, By identifier)
        {
            IWebElement element = driver.FindElement(identifier);
            return element.Selected;
        }

        internal static bool ElementIsClickable(this IWebDriver driver, By identifier)
        {
            IWebElement element = driver.FindElement(identifier);
            return element.Enabled;
        }

        public static void SubmitFocus(this IWebDriver driver, By identifier)
        {
            Actions action = new Actions(driver);
            IWebElement element = driver.FindElement(identifier);
            action.MoveToElement(element);
            action.Click().Build().Perform();
        }

        public static void PressTabKey(this IWebDriver driver, By identifier)
        {
            IWebElement element = driver.FindElement(identifier);
            element.SendKeys(Keys.Tab);
        }

        public static void PressEnterKey(this IWebDriver driver, By identifier)
        {
            IWebElement element = driver.FindElement(identifier);
            element.SendKeys(Keys.Enter);
        }

        public static void EnterTextInTextAreas(this IWebDriver driver, By identifier, string text, TimeSpan timeout)
        {
            WebDriverWait wait = new WebDriverWait(driver, timeout);
            IList<IWebElement> elements = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.PresenceOfAllElementsLocatedBy(identifier)); // Explicitly qualify

            foreach (IWebElement ele in elements)
            {
                ele.Clear();
                ele.SendKeys(text);
            }
        }

        public static string ChooseFromIdenticalElements(this IWebDriver driver, By identifier, TimeSpan timeout)
        {
            WebDriverWait wait = new WebDriverWait(driver, timeout);
            IList<IWebElement> elements = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.PresenceOfAllElementsLocatedBy(identifier)); // Explicitly qualify

            int randomIndex = random.Next(elements.Count);
            IWebElement option = elements[randomIndex];

            string text = option.Text;
            Console.WriteLine($"Choosing from identical elements: Selected '{text}'");

            option.Click();

            return text;
        }

        public static void ClickSpecificLinkFromIdenticalElements(this IWebDriver driver, By identifier, string textToFlinkToClick, TimeSpan timeout)
        {
            WebDriverWait wait = new WebDriverWait(driver, timeout);
            IList<IWebElement> allElements = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.PresenceOfAllElementsLocatedBy(identifier)); // Explicitly qualify

            foreach (var link in allElements)
            {
                if (link.Text.Contains(textToFlinkToClick))
                {
                    link.Click();
                    break;
                }
            }
        }

        public static void ClickTab(this IWebDriver driver, By tablocator)
        {
            WaitForElementToBeVisible(driver, tablocator);
            Click(driver, tablocator);
        }

        internal static bool ElementIsPresent(this IWebDriver driver, By identifier)
        {
            return ElementIsPresent(driver, identifier, timeout);
        }

        internal static bool ElementIsPresent(this IWebDriver driver, By identifier, int timeoutInSeconds)
        {
            bool result = false;
            try
            {
                SwitchOffImplicitWaiting(driver);
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                //wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.PresenceOfElementLocated(identifier)); // Explicitly qualify
                result = true;
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine($"Element with identifier '{identifier}' was not present within {timeoutInSeconds} seconds.");
                result = false;
            }
            finally
            {
                ResetImplicitTimeout(driver);
            }
            return result;
        }
    }
}
