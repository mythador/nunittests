namespace UtilityApp.Web.Services
{
    /// <summary>
    /// Provides simple utility functions used by the MVC application:
    /// 1. Counting vowels in a string.
    /// 2. Determining whether a year is a leap year.
    /// 3. Checking whether an integer is a palindrome.
    /// </summary>
    public class UtilityService
    {
        /// <summary>
        /// Counts the number of English vowels (a, e, i, o, u) in the input string.
        /// The check is case-insensitive and ignores any non-letter characters.
        /// </summary>
        /// <param name="input">The text to inspect. Can be null or empty.</param>
        /// <returns>
        /// The number of vowels found in <paramref name="input"/>.
        /// Returns 0 if the input is null or an empty string.
        /// </returns>
        public int CountVowels(string? input)
        {
            // Guard clause: if the string is null or empty, there are no vowels to count.
            if (string.IsNullOrEmpty(input))
            {
                return 0;
            }

            // Set of English vowels in both lowercase and uppercase.
            // Using a HashSet<char> makes membership checks O(1).
            var vowels = new HashSet<char>
            {
                'a','e','i','o','u',
                'A','E','I','O','U'
            };

            // Count how many characters in the string are contained in the vowel set.
            return input.Count(c => vowels.Contains(c));
        }

        /// <summary>
        /// Determines whether the specified year is a leap year using the
        /// Gregorian calendar rules.
        ///
        /// Rules:
        /// - A year divisible by 400 is a leap year.
        /// - Otherwise, a year divisible by 100 is NOT a leap year.
        /// - Otherwise, a year divisible by 4 is a leap year.
        /// - All other years are not leap years.
        /// </summary>
        /// <param name="year">The year to evaluate. Must be greater than or equal to 1.</param>
        /// <returns><c>true</c> if the year is a leap year; otherwise, <c>false</c>.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="year"/> is less than 1 (invalid year).
        /// </exception>
        public bool IsLeapYear(int year)
        {
            // Validate input range according to assignment requirements.
            if (year < 1)
            {
                throw new ArgumentException("Year must be greater than or equal to 1.", nameof(year));
            }

            // If the year is divisible by 400, it is always a leap year.
            if (year % 400 == 0)
            {
                return true;
            }

            // If the year is divisible by 100 (but not 400), it is not a leap year.
            if (year % 100 == 0)
            {
                return false;
            }

            // If the year is divisible by 4 (but not by 100), it is a leap year.
            if (year % 4 == 0)
            {
                return true;
            }

            // All other years are not leap years.
            return false;
        }

        /// <summary>
        /// Determines whether the specified integer is a palindrome.
        /// A number is a palindrome if it reads the same forwards and backwards.
        ///
        /// Negative numbers are defined as non-palindromes.
        /// Single-digit numbers (0–9) are always palindromes.
        /// This implementation uses only mathematical operations (no string conversion).
        /// </summary>
        /// <param name="number">The integer value to inspect.</param>
        /// <returns>
        /// <c>true</c> if <paramref name="number"/> is a palindrome; otherwise, <c>false</c>.
        /// </returns>
        public bool IsPalindromeNumber(int number)
        {
            // Negative values are explicitly not considered palindromes.
            if (number < 0)
            {
                return false;
            }

            // Any single-digit number (0–9) is trivially a palindrome.
            if (number <= 9)
            {
                return true;
            }

            // Store the original value so we can compare with the reversed number at the end.
            // Use long for intermediate reversed value to reduce overflow risk.
            long original = number;
            int n = number;
            long reversed = 0;

            // Build the reversed number digit by digit.
            while (n > 0)
            {
                int digit = n % 10;          // Extract the last digit.
                reversed = reversed * 10 + digit; // Append digit to the reversed value.
                n /= 10;                     // Drop the last digit from n.
            }

            // A number is a palindrome if the reversed digits match the original value.
            return reversed == original;
        }
    }
}
