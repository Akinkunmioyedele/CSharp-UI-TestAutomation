DemoBlaze Test Automation Framework
===================================

This project is a reliable and scalable test automation framework for the [DemoBlaze web application](https://www.demoblaze.com/). It is built with C# and leverages modern design patterns and best practices to ensure maintainable, reliable, and efficient automated tests.

🚀 Key Features and Technical Highlights
----------------------------------------

*   **Behavior-Driven Development (BDD):** The framework uses **Reqnroll** to define test scenarios in plain, human-readable language (Gherkin syntax). This promotes collaboration between technical and non-technical team members and ensures tests are easy to understand.
    
*   **Page Object Model (POM):** A core implementation of the Page Object Model ensures that all web pages are represented by dedicated classes, which separate UI elements and interactions from the test scenarios. This pattern ensures **test reusability** and **easy maintenance** as the application's UI changes.
    
*   **Dependency Injection (DI):** The framework uses the **Reqnroll.BoDi** container to manage dependencies. This is a common and effective practice within the BDD community, ensuring that your test code remains clean and decoupled.
    
*   **Cross-Browser Support:** The framework includes dedicated factories for **Chrome**, **Firefox**, and **Internet Explorer**, enabling easy test execution across different browsers to ensure broad compatibility.
    
*   **Automated Driver Management:** **WebDriverManager** is integrated to automatically download and manage the necessary browser driver binaries, eliminating the need for manual setup and ensuring tests run on a consistent environment.
    
*   **Dynamic Timeouts:** The framework implements dynamic waits (both implicit and explicit) to manage how long Selenium WebDriver waits for an element before failing. This is crucial for creating **stable and reliable tests** that are not prone to flakiness.
    
*   **Centralized Context Management:** The use of **Context Injection**, **Feature Context**, and **Scenario Context** allows for the efficient management of data and state throughout the test lifecycle, from feature to scenario execution.
    
*   **Flexible Browser Properties:** The framework allows for the easy configuration of various browser properties, such as a browser running in maximised mode, in **Incognito**, or in **Headless** mode.
    
*   **Automated Screenshot on Failure:** The framework is configured to automatically capture a **screenshot at the exact point of failure** and save it to a known directory. This is an essential feature for debugging and post-execution analysis.
    
*   **Resilient Locator Strategy:** By using self-written **XPath** or **CSS Selectors** as opposed to default inspected ones, the framework achieves more stable and cleaner locators that are less likely to break with minor UI changes.
    
*   **Extensible WebDriver Behavior:** A static WebDriverExtension class is implemented to extend the base WebDriver functionality with custom, reusable methods. This encapsulates common user actions and promotes code cleanliness across the entire project.
    
*   **Framework Listeners:** The implementation of framework listeners allows the framework to listen for events during test execution and perform actions based on those events. This is used for advanced features like **automatic logging**, **reporting**, and **attaching screenshots** at the point of failure.
    
*   **Comprehensive HTML Reporting:** The framework uses **Extent Report** to generate professional, detailed, and shareable HTML reports. This provides a clean overview of test results, including pass/fail status, duration, and detailed step information.
    
*   **Environment-Specific Configuration:** The use of a .runsettings file demonstrates an understanding of managing different testing environments (e.g., UAT, Staging, Production) and test data, which is a key practice for a strong **CI/CD DevOps Model**.
    
*   **Test Prerequisites:** The framework includes the capacity to perform test prerequisites, such as inserting or clearing records in a database before a test begins.
    

🛠️ Technologies Used
---------------------

*   **C# / .NET:** The primary programming language and runtime environment for the project.
    
*   **Reqnroll:** The **Behavior-Driven Development (BDD)** framework for .NET.
    
*   **Selenium WebDriver:** The browser automation library used to interact with web elements.
    
*   **NUnit:** The test runner used to execute the test scenarios.
    
*   **Reqnroll.BoDi:** The dependency injection container that manages and provides dependencies to test classes.
    
*   **WebDriverManager:** Automates the download and management of browser driver executables.
    
*   **Extent Report:** A robust reporting tool for generating detailed HTML reports.
    

📁 Project Structure
--------------------

*   **\*\*/\*.feature:** The Reqnroll feature files containing human-readable acceptance criteria in Gherkin syntax.
    
*   **\*\*/\*.cs:** The C# code-behind files for each feature file, containing the glue code that connects the Gherkin steps to the C# methods.
    
*   **Pages/:** The core of the **Page Object Model**, with a class for each web page.
    
*   **BrowserFactories/:** Contains the factory classes for creating and configuring IWebDriver instances for each supported browser.
    
*   **Hooks/:** Contains the Reqnroll hooks for setting up and tearing down the test environment for each scenario.
    

🚀 Getting Started
------------------

Follow these instructions to set up and run the test suite on your local machine.

### Prerequisites

*   [.NET SDK](https://dotnet.microsoft.com/download) (Version 6.0 or higher)
    
*   [Visual Studio](https://visualstudio.microsoft.com/) or another C# IDE (like VS Code with the C# extension)
    

### Installation

1.  git clone https://github.com/uzimanOye-QA/CSharp-UI-TestAutomation.git
2.  cd your-project-name
    
3.  dotnet restore
    
