\# Testing Philosophy



For this project I tried to keep the testing approach simple and consistent. Each function in `UtilityService` does one clear job, so I wrote tests that focus on that job and nothing else. I followed the Arrange–Act–Assert (AAA) pattern: the `SetUp` method creates a new `UtilityService` (Arrange), each test calls a single method (Act), and then I have one Assert that checks the result. I grouped the tests by method (`CountVowels`, `IsLeapYear`, `IsPalindromeNumber`) so it’s easy to see which tests belong to which function.



When choosing test cases, I started with the obvious “normal” examples from the assignment and then added edge cases around them. For `CountVowels` that meant regular words, all vowels, no vowels, empty strings, `null`, and strings with numbers and punctuation. For `IsLeapYear` I used the sample years plus extra cases to hit all three rules (divisible by 4, 100, and 400). For the palindrome function I included zero, single digits, small palindromes, big palindromes, numbers that end in zero, and some clearly non-palindrome numbers. I used NUnit’s `\[TestCase]` attribute a lot so I could cover more inputs without writing a separate test method for each one.



Test names follow the pattern `MethodName\_Scenario\_ExpectedResult` (for example, `IsLeapYear\_1900\_DivisibleBy100Not400\_ReturnsFalse`). That way, if a test fails, the name already tells me what broke. Special behaviors like throwing an exception for invalid leap years or treating negative numbers as non-palindromes got their own test methods so they don’t get lost in the normal cases.



---



\## Coverage Analysis



Overall, I think the tests do a solid job of catching bad or unexpected data for these three functions. `CountVowels` checks how the code behaves with `null`, empty strings, strings full of symbols and numbers, and mixed upper/lower case, so it shouldn’t blow up if the user types something odd. The leap year tests are aimed at the common logic mistakes: forgetting the “divisible by 100 means not a leap year” rule, or mishandling the “divisible by 400” exception.



I made sure to include tests that hit invalid inputs, not just “happy paths.” `IsLeapYear` throws an `ArgumentException` for 0 and negative years, and there are tests that confirm that behavior. For the palindrome function, I check negative numbers (should be false), numbers ending in zero (like 10 and 100), and a large palindrome to make sure the math-based reversal works for more than just small values.



There are some things I didn’t try to cover. I don’t do performance or load testing; these functions are small enough that it’s not really necessary for this assignment. I also don’t test anything outside the `UtilityService` class—no MVC routing, no view rendering, and no integration with Docker. If this were a bigger project, I might add integration or UI tests, but here I focused on getting good unit-level coverage of the three required functions.



---



\## Test Summary



\- \*\*Total number of tests written:\*\* 37



\- \*\*Breakdown by function\*\*

&nbsp; - `CountVowels`

&nbsp;   - 8 `\[TestCase]` inputs in `CountVowels\_ReturnsExpectedCount`

&nbsp;   - 1 `null` case in `CountVowels\_NullInput\_ReturnsZero`  

&nbsp;   - \*\*Total: 9 tests\*\*

&nbsp; - `IsLeapYear`

&nbsp;   - 11 valid-year cases in `IsLeapYear\_ValidYears\_ReturnsExpected`

&nbsp;   - 3 invalid-year exception cases in `IsLeapYear\_InvalidYear\_ThrowsArgumentException`  

&nbsp;   - \*\*Total: 14 tests\*\*

&nbsp; - `IsPalindromeNumber`

&nbsp;   - 12 cases (palindromes, non-palindromes, zero, single digits) in `IsPalindromeNumber\_ValidInputs\_ReturnsExpected`

&nbsp;   - 2 negative-number cases in `IsPalindromeNumber\_NegativeInputs\_ReturnsFalse`  

&nbsp;   - \*\*Total: 14 tests\*\*



\### Challenges Encountered



One small challenge was making sure I hit all the different edge cases without writing a huge amount of copy-and-paste test code. Using `\[TestCase]` helped a lot with that. I also temporarily added an intentionally failing test just to confirm that the NUnit setup and Test Explorer were working the way I expected. Another area that took a bit of thought was the palindrome function, since it’s not allowed to use strings. I had to be careful with the math to reverse the number and then add tests for things like numbers ending in zero and larger values to make sure that logic was actually correct.



