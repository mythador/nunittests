\# UtilityApp



ASP.NET Core MVC application with three small utility functions and a comprehensive NUnit test suite.  

The MVC app can run locally in Visual Studio or inside a Docker container.



\## Project Overview



The application exposes three utilities on a single web page:



1\. \*\*Count Vowels\*\*  

&nbsp;  - Counts English vowels (a, e, i, o, u) in a text string.  

&nbsp;  - Case-insensitive, ignores non-letter characters, returns 0 for null/empty.



2\. \*\*Is Leap Year\*\*  

&nbsp;  - Determines whether a given year is a leap year according to Gregorian rules.  

&nbsp;  - Throws `ArgumentException` for years less than 1.



3\. \*\*Is Palindrome Number\*\*  

&nbsp;  - Checks if an integer reads the same forwards and backwards.  

&nbsp;  - Uses only mathematical operations (no string conversion).  

&nbsp;  - Negative numbers are not palindromes; single digits (0–9) are.



Each function is implemented in `UtilityService` and exercised via an MVC form and NUnit tests.



---



\## Project Structure



&nbsp;   UtilityApp/

&nbsp;   ├── UtilityApp.Web/              # ASP.NET Core MVC application

&nbsp;   │   ├── Controllers/

&nbsp;   │   │   └── HomeController.cs

&nbsp;   │   ├── Models/

&nbsp;   │   │   └── InputModel.cs

&nbsp;   │   ├── Services/

&nbsp;   │   │   └── UtilityService.cs

&nbsp;   │   ├── Views/

&nbsp;   │   │   └── Home/

&nbsp;   │   │       └── Index.cshtml

&nbsp;   │   │   └── Shared/

&nbsp;   │   │       └── \_Layout.cshtml

&nbsp;   │   ├── Dockerfile

&nbsp;   │   └── Program.cs

&nbsp;   │

&nbsp;   └── UtilityApp.Tests/            # NUnit test project

&nbsp;       ├── UtilityServiceTests.cs

&nbsp;       └── UtilityApp.Tests.csproj



---



\## Prerequisites



\- Windows with \*\*Visual Studio 2022\*\*

&nbsp; - Workloads:

&nbsp;   - ASP.NET and web development  

&nbsp;   - .NET desktop development (optional but common)

\- \*\*.NET SDK\*\* 8.0 (or the version used by the project)

\- \*\*Docker Desktop\*\* (for containerization)

\- \*\*Git\*\*



---



\## Getting the Code



1\. Clone the repository:



&nbsp;      git clone https://github.com/<your-username>/<your-repo-name>.git

&nbsp;      cd <your-repo-name>



2\. Open the solution file `UtilityApp.sln` in Visual Studio 2022.



---



\## Running the MVC Application in Visual Studio



1\. In Visual Studio, set \*\*`UtilityApp.Web`\*\* as the \*\*Startup Project\*\*.

2\. Choose the `https` or `IIS Express` profile.

3\. Press \*\*F5\*\* (Debug) or \*\*Ctrl+F5\*\* (Run without debugging).

4\. The browser should open to the home page with three sections:

&nbsp;  - Vowel Counter  

&nbsp;  - Leap Year Checker  

&nbsp;  - Palindrome Checker  



---



\## Running the NUnit Test Suite



The tests live in `UtilityApp.Tests` and target \*\*NUnit 4.x\*\*.



1\. Ensure the following NuGet packages are installed/updated in `UtilityApp.Tests`:

&nbsp;  - `NUnit` (4.x)  

&nbsp;  - `NUnit3TestAdapter`  

&nbsp;  - `Microsoft.NET.Test.Sdk`

2\. Build the solution.

3\. Open \*\*Test → Test Explorer\*\* in Visual Studio.

4\. Click \*\*Run All Tests\*\*.



You should see a collection of tests for:



\- `CountVowels\_\*`  

\- `IsLeapYear\_\*`  

\- `IsPalindromeNumber\_\*`



All tests should pass.



---



\## Running the Application in Docker



The MVC app is containerized using the `Dockerfile` in `UtilityApp.Web`.



\### 1. Build the Docker Image



From a terminal in the `UtilityApp.Web` folder:



&nbsp;      docker build -t utilityapp-web .



This uses a multi-stage build to publish the app and create a lean runtime image.



\### 2. Run the Container



Inside the container the app listens on \*\*port 8080\*\*.



If port 8080 is free on your host, you can run:



&nbsp;      docker run --rm -p 8080:8080 utilityapp-web



Then browse to:



> http://localhost:8080



\*\*Note:\*\* On some systems, port 8080 may already be reserved or blocked.  

In that case you can map an alternative host port (for example, 8081) to container port 8080:



&nbsp;      docker run --rm -p 8081:8080 utilityapp-web



Then browse to:



> http://localhost:8081



---



\## How the Application Works



\- `HomeController` exposes three POST actions:

&nbsp; - `CountVowels`

&nbsp; - `CheckLeapYear`

&nbsp; - `CheckPalindrome`

\- All three actions use a shared `InputModel`:

&nbsp; - Holds input values for text, year, and number.

&nbsp; - Stores result fields so the same view can display outputs.

\- `UtilityService` contains the core logic:

&nbsp; - `CountVowels(string? input)`

&nbsp; - `IsLeapYear(int year)`

&nbsp; - `IsPalindromeNumber(int number)`

\- `UtilityServiceTests` uses NUnit with the AAA pattern and `\[TestCase]` attributes to cover:

&nbsp; - Normal cases

&nbsp; - Edge cases (empty strings, null, zero, single digits, large numbers)

&nbsp; - Error cases (invalid year ranges and exceptions)

&nbsp; - Special cases (case sensitivity, special characters, numbers ending in zero)



---



\## Notes



\- The project is designed for education/testing-focused scenarios:

&nbsp; - Logic is kept in a single service class for easy unit testing.

&nbsp; - The MVC layer is intentionally simple so the emphasis is on NUnit tests and coverage.

\- Feel free to fork/extend:

&nbsp; - Add more utility functions.  

&nbsp; - Introduce dependency injection for `UtilityService`.  

&nbsp; - Expand the UI styling or validation rules.



