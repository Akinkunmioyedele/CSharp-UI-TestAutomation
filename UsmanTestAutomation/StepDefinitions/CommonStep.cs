using AventStack.ExtentReports;
using AventStack.ExtentReports.Gherkin.Model;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;
using DemoBlazeTestFramework.Pages;
using DemoBlazeUIAutomation.SetUps;
using OpenQA.Selenium;
using Reqnroll;

using Reqnroll.BoDi;

using System;

using System.IO;

using System.Linq.Expressions;



namespace DemoBlazeTestFramework.StepDefinitions

{

    [Binding]

    public class CommonStep

    {

        private readonly Context _context;

        private readonly IObjectContainer _objectContainer;

        private readonly ScenarioContext _scenarioContext;

        private readonly FeatureContext _featureContext;



        private static ExtentReports? report;

        private static ExtentTest? feature;

        private ExtentTest? scenario;



        public CommonStep(

          Context context,

          IObjectContainer objectContainer,

          ScenarioContext scenarioContext,

          FeatureContext featureContext)

        {

            _context = context;

            _objectContainer = objectContainer;
            _scenarioContext = scenarioContext;
            _featureContext = featureContext;

        }



        [BeforeTestRun]

        public static void ReportGenerator()

        {

            string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "TestResult.html");



            var htmlReporter = new ExtentSparkReporter(reportPath);

            htmlReporter.Config.Theme = Theme.Dark;
            htmlReporter.Config.DocumentTitle = "DemoBlaze Automation Report";
            htmlReporter.Config.ReportName = "DemoBlaze Regression Tests";




            report = new ExtentReports();

            report.AttachReporter(htmlReporter);

            report.AddSystemInfo("Host Name", "Local Host");

            report.AddSystemInfo("Environment", "Production");

            report.AddSystemInfo("User", "Usman A. Oyedele");



        }



        [AfterTestRun]

        public static void ReportCleaner()

        {

            report?.Flush();

        }



        [BeforeFeature]

        public static void BeforeFeature(FeatureContext featureContext)

        {

            if (report == null)

                throw new Exception("Extent report is not initialized. Call ReportGenerator first.");



            feature = report.CreateTest<Feature>(featureContext.FeatureInfo.Title);

        }



        [BeforeScenario]

        public void SetupScenario()

        {

            _context.LoadDemoblazeApplication();


            if (_context.driver == null)

                throw new InvalidOperationException("WebDriver not initialized.");
            _objectContainer.RegisterInstanceAs<IWebDriver>(_context.driver);
            if (feature == null)

                throw new Exception("Feature node  not initialized.");



            scenario = feature.CreateNode<Scenario>(_scenarioContext.ScenarioInfo.Title);

        }

 
        [Given("that Demoblaze application is loaded")]

        public void GivenThatDemoblazeApplicationIsLoaded()

        {

            // Placeholder if needed

        }







        [AfterStep]

        public void StepsInTheReport()

        {

            var stepType = _scenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();

            var stepText = _scenarioContext.StepContext.StepInfo.Text;



            if (scenario == null) return;



            if (_scenarioContext.TestError == null)

            {

                switch (stepType)

                {

                    case "Given":

                        scenario.CreateNode<Given>(stepText);

                        break;

                    case "When":

                        scenario.CreateNode<When>(stepText);

                        break;

                    case "Then":

                        scenario.CreateNode<Then>(stepText);

                        break;

                }

            }

            else

            {

                switch (stepType)

                {

                    case "Given":

                        scenario.CreateNode<Given>(stepText).Fail(_scenarioContext.TestError.Message);

                        break;

                    case "When":

                        scenario.CreateNode<When>(stepText).Fail(_scenarioContext.TestError.Message);

                        break;

                    case "Then":

                        scenario.CreateNode<Then>(stepText).Fail(_scenarioContext.TestError.Message);

                        break;

                }
                scenario.Log(Status.Fail, _scenarioContext.TestError.StackTrace);

            }

        }



        // [AfterScenario]

        [AfterScenario]

        public void CloseApplicationUnderTest()

        {

            try

            {

                if (_scenarioContext.TestError != null)  // Test failed

                {

                    string scenarioName = _scenarioContext.ScenarioInfo.Title;

                    string directory = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");


                    TakeScreenshotAtThePointOfTestFailure(directory, scenarioName);
                    scenario?.Log(Status.Fail, _scenarioContext.TestError.StackTrace);
                    //scenario?.AddScreenCaptureFromPath(Path.Combine("Screenshots", $"{scenarioName}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png"));


                }

            }

            catch (Exception)

            {

                // Ignore errors during screenshot

            }

            finally

            {

                _context.ShutdownDemoBlazeApplication();

            }

        }

        //private string TakeScreenshotForStep(string scenarioName, string stepName)
        //{
        //    if (_context.driver is null) return string.Empty;

        //    string dir = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");
        //    Directory.CreateDirectory(dir);
        //    string fileName = $"{scenarioName}_{stepName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
        //    string path = Path.Combine(dir, fileName);

        //    var screenshot = ((ITakesScreenshot)_context.driver).GetScreenshot();
        //    screenshot.SaveAsFile(path);

        //    return path;
        //}



        public void TakeScreenshotAtThePointOfTestFailure(string directory, string scenarioName)

        {

            // Add a check to ensure the driver is not null

            if (_context.driver is not null)

            {

                Directory.CreateDirectory(directory);

                Screenshot screenshot = ((ITakesScreenshot)_context.driver).GetScreenshot();

                string path = Path.Combine(directory, $"{scenarioName}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png");

                // screenshot.SaveAsFile(path, ScreenshotImageFormat.png);
                screenshot.SaveAsFile(path);


            }

        }






    }

}