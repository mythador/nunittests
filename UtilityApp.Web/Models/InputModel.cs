namespace UtilityApp.Web.Models
{
    /// <summary>
    /// View model used by the Home/Index page.
    /// It groups together all inputs and outputs for the three utility functions:
    /// 1) vowel counting, 2) leap year checking, and 3) palindrome number checking.
    /// </summary>
    public class InputModel
    {
        /// <summary>
        /// Text entered by the user for the vowel-counting utility.
        /// </summary>
        public string? VowelText { get; set; }

        /// <summary>
        /// Year value entered by the user for leap year checking.
        /// Nullable so the form can be displayed before any value is provided.
        /// </summary>
        public int? Year { get; set; }

        /// <summary>
        /// Integer value entered by the user for palindrome number checking.
        /// Nullable so the form can be displayed before any value is provided.
        /// </summary>
        public int? PalindromeNumber { get; set; }

        /// <summary>
        /// Result of the vowel-counting utility.
        /// Populated by the controller after calling <see cref="Services.UtilityService.CountVowels(string?)"/>.
        /// </summary>
        public int? VowelCountResult { get; set; }

        /// <summary>
        /// Result of the leap-year utility.
        /// True = leap year, False = not a leap year, null = not yet evaluated.
        /// </summary>
        public bool? IsLeapYearResult { get; set; }

        /// <summary>
        /// Result of the palindrome-number utility.
        /// True = number is a palindrome, False = not a palindrome, null = not yet evaluated.
        /// </summary>
        public bool? IsPalindromeResult { get; set; }
    }
}
