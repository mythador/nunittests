using UtilityApp.Web.Services;

namespace UtilityApp.Tests
{
    /// <summary>
    /// NUnit test suite for <see cref="UtilityService"/>.
    /// Covers:
    /// - CountVowels (normal, edge, and null cases)
    /// - IsLeapYear (normal cases and exception scenarios)
    /// - IsPalindromeNumber (palindromes, non-palindromes, and negatives)
    /// </summary>
    [TestFixture]
    public class UtilityServiceTests
    {
        /// <summary>
        /// System under test. Initialized fresh before each test method.
        /// </summary>
        private UtilityService _service = null!;

        /// <summary>
        /// Arrange step shared by all tests.
        /// Creates a new <see cref="UtilityService"/> instance before each test.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _service = new UtilityService();
        }

        // --------------------------------------------------------------------
        // CountVowels tests
        // --------------------------------------------------------------------

        /// <summary>
        /// Verifies that CountVowels returns the expected count for a variety
        /// of normal and edge-case inputs using parameterized TestCase data.
        /// </summary>
        /// <param name="input">The input string to analyze.</param>
        /// <param name="expected">The expected vowel count.</param>
        // CountVowels – main cases
        [TestCase("hello", 2, TestName = "CountVowels_hello_Returns2")]
        [TestCase("AEIOU", 5, TestName = "CountVowels_AllUppercaseVowels_Returns5")]
        [TestCase("xyz", 0, TestName = "CountVowels_NoVowels_Returns0")]
        [TestCase("Hello World!", 3, TestName = "CountVowels_HelloWorldWithPunctuation_Returns3")]
        [TestCase("", 0, TestName = "CountVowels_EmptyString_Returns0")]
        [TestCase("12345!@#ae", 2, TestName = "CountVowels_NumbersAndSpecialsWithVowels_Returns2")]
        [TestCase("Programming Is FUN!", 5, TestName = "CountVowels_MixedCaseSentence_Returns5")]
        [TestCase("a", 1, TestName = "CountVowels_SingleVowel_Returns1")]
        // This test case is intentionally incorrect to demonstrate a failing test
        //[TestCase("hello", 99, TestName = "CountVowels_ForceFail_Hello")]
        public void CountVowels_ReturnsExpectedCount(string input, int expected)
        {
            // Arrange is in SetUp

            // Act
            var result = _service.CountVowels(input);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }

        /// <summary>
        /// Ensures CountVowels safely handles a null input by returning 0
        /// instead of throwing an exception.
        /// </summary>
        [Test]
        public void CountVowels_NullInput_ReturnsZero()
        {
            // Arrange is in SetUp

            // Act
            var result = _service.CountVowels(null);

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        /*
        // This test is designed to fail to demonstrate test failure handling
        public void CountVowels_ForceFail(string input, int expected)
        {
            var result = _service.CountVowels(input);
            Assert.That(result, Is.EqualTo(expected)); // will fail
        }
        */

        // --------------------------------------------------------------------
        // IsLeapYear tests
        // --------------------------------------------------------------------

        /// <summary>
        /// Verifies that IsLeapYear returns the correct result for a variety
        /// of valid years, covering rules for divisibility by 4, 100, and 400.
        /// </summary>
        /// <param name="year">Year to evaluate.</param>
        /// <param name="expected">Expected leap-year result.</param>
        // IsLeapYear – valid years, covering all branches
        [TestCase(2024, true, TestName = "IsLeapYear_2024_DivisibleBy4_ReturnsTrue")]
        [TestCase(2023, false, TestName = "IsLeapYear_2023_NotDivisibleBy4_ReturnsFalse")]
        [TestCase(2000, true, TestName = "IsLeapYear_2000_DivisibleBy400_ReturnsTrue")]
        [TestCase(1900, false, TestName = "IsLeapYear_1900_DivisibleBy100Not400_ReturnsFalse")]
        [TestCase(2100, false, TestName = "IsLeapYear_2100_DivisibleBy100Not400_ReturnsFalse")]
        [TestCase(1600, true, TestName = "IsLeapYear_1600_DivisibleBy400_ReturnsTrue")]
        [TestCase(4, true, TestName = "IsLeapYear_4_BasicLeapYear_ReturnsTrue")]
        [TestCase(1, false, TestName = "IsLeapYear_1_MinValidYearNotLeap_ReturnsFalse")]
        [TestCase(1996, true, TestName = "IsLeapYear_1996_DivisibleBy4Not100_ReturnsTrue")]
        [TestCase(1999, false, TestName = "IsLeapYear_1999_NormalYear_ReturnsFalse")]
        [TestCase(4000, true, TestName = "IsLeapYear_4000_LargeYearLeap_ReturnsTrue")]
        public void IsLeapYear_ValidYears_ReturnsExpected(int year, bool expected)
        {
            // Arrange done in SetUp

            // Act
            var result = _service.IsLeapYear(year);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }

        /// <summary>
        /// Ensures IsLeapYear throws an ArgumentException for invalid year
        /// values (zero or negative), as required by the specification.
        /// </summary>
        /// <param name="invalidYear">An invalid year value (0 or negative).</param>
        // IsLeapYear – invalid years should throw ArgumentException
        [TestCase(0, TestName = "IsLeapYear_YearZero_ThrowsArgumentException")]
        [TestCase(-1, TestName = "IsLeapYear_NegativeYear_ThrowsArgumentException")]
        [TestCase(-5, TestName = "IsLeapYear_NegativeFive_ThrowsArgumentException")]
        public void IsLeapYear_InvalidYear_ThrowsArgumentException(int invalidYear)
        {
            // Arrange done in SetUp

            // Act + Assert
            Assert.Throws<ArgumentException>(() => _service.IsLeapYear(invalidYear));
        }

        // --------------------------------------------------------------------
        // IsPalindromeNumber tests
        // --------------------------------------------------------------------

        /// <summary>
        /// Verifies IsPalindromeNumber for a variety of positive integers,
        /// including zero, single-digit, multi-digit palindromes, and
        /// non-palindromes of differing lengths.
        /// </summary>
        /// <param name="number">Number to evaluate.</param>
        /// <param name="expected">Expected palindrome result.</param>
        // IsPalindromeNumber – main cases
        [TestCase(121, true, TestName = "IsPalindromeNumber_121_OddDigits_ReturnsTrue")]
        [TestCase(12321, true, TestName = "IsPalindromeNumber_12321_OddDigits_ReturnsTrue")]
        [TestCase(1001, true, TestName = "IsPalindromeNumber_1001_EvenDigits_ReturnsTrue")]
        [TestCase(0, true, TestName = "IsPalindromeNumber_0_ZeroIsPalindrome")]
        [TestCase(7, true, TestName = "IsPalindromeNumber_7_SingleDigit_ReturnsTrue")]
        [TestCase(9, true, TestName = "IsPalindromeNumber_9_SingleDigit_ReturnsTrue")]
        [TestCase(11, true, TestName = "IsPalindromeNumber_11_TwoDigits_ReturnsTrue")]
        [TestCase(123454321, true, TestName = "IsPalindromeNumber_LargeOddDigits_ReturnsTrue")]
        [TestCase(10, false, TestName = "IsPalindromeNumber_10_EndsWithZero_ReturnsFalse")]
        [TestCase(100, false, TestName = "IsPalindromeNumber_100_EndsWithZero_ReturnsFalse")]
        [TestCase(123, false, TestName = "IsPalindromeNumber_123_NotPalindrome_ReturnsFalse")]
        [TestCase(12345, false, TestName = "IsPalindromeNumber_12345_NotPalindrome_ReturnsFalse")]
        public void IsPalindromeNumber_ValidInputs_ReturnsExpected(int number, bool expected)
        {
            // Arrange done in SetUp

            // Act
            var result = _service.IsPalindromeNumber(number);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }

        /// <summary>
        /// Ensures IsPalindromeNumber returns false for negative integers,
        /// because the specification defines negative numbers as non-palindromes.
        /// </summary>
        /// <param name="number">A negative integer.</param>
        // Negative numbers must NOT be palindromes
        [TestCase(-121, TestName = "IsPalindromeNumber_Negative121_ReturnsFalse")]
        [TestCase(-1, TestName = "IsPalindromeNumber_NegativeOne_ReturnsFalse")]
        public void IsPalindromeNumber_NegativeInputs_ReturnsFalse(int number)
        {
            // Arrange done in SetUp

            // Act
            var result = _service.IsPalindromeNumber(number);

            // Assert
            Assert.That(result, Is.False);
        }
    }
}
