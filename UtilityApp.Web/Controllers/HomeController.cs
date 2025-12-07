using Microsoft.AspNetCore.Mvc;
using UtilityApp.Web.Models;
using UtilityApp.Web.Services;

namespace UtilityApp.Web.Controllers
{
    /// <summary>
    /// MVC controller for the main page of the application.
    /// It coordinates user input from the web form with the <see cref="UtilityService"/>
    /// and passes an <see cref="InputModel"/> back to the view to display results.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly UtilityService _utilityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="HomeController"/> class.
        /// For this assignment, the <see cref="UtilityService"/> is created directly.
        /// In a larger application, it would typically be injected via DI.
        /// </summary>
        public HomeController()
        {
            // For a small assignment, direct new is fine.
            // If they later want DI, we can wire UtilityService in Program.cs.
            _utilityService = new UtilityService();
        }

        /// <summary>
        /// Handles GET requests for the home page.
        /// Renders the initial form with an empty <see cref="InputModel"/>.
        /// </summary>
        /// <returns>The Index view with a new, empty model.</returns>
        [HttpGet]
        public IActionResult Index()
        {
            return View(new InputModel());
        }

        /// <summary>
        /// Handles POST requests for the vowel-counting section of the form.
        /// Uses <see cref="UtilityService.CountVowels(string?)"/> and returns the
        /// same Index view with the updated result.
        /// </summary>
        /// <param name="model">
        /// The current <see cref="InputModel"/> containing user input and any
        /// previously calculated results.
        /// </param>
        /// <returns>The Index view with <see cref="InputModel.VowelCountResult"/> populated.</returns>
        [HttpPost]
        public IActionResult CountVowels(InputModel model)
        {
            // Act: call the service to compute the vowel count for the given text.
            model.VowelCountResult = _utilityService.CountVowels(model.VowelText);

            // Return the same view so all three sections stay on a single page.
            return View("Index", model);
        }

        /// <summary>
        /// Handles POST requests for the leap-year section of the form.
        /// Validates the year and calls <see cref="UtilityService.IsLeapYear(int)"/>.
        /// If the year is invalid, a model validation error is added.
        /// </summary>
        /// <param name="model">
        /// The <see cref="InputModel"/> containing the year to check and
        /// other fields from the page.
        /// </param>
        /// <returns>
        /// The Index view with <see cref="InputModel.IsLeapYearResult"/> set
        /// or a validation error if the input is invalid.
        /// </returns>
        [HttpPost]
        public IActionResult CheckLeapYear(InputModel model)
        {
            // Only evaluate if a value was provided.
            if (model.Year.HasValue)
            {
                try
                {
                    // Act: call the service to determine if the year is a leap year.
                    model.IsLeapYearResult = _utilityService.IsLeapYear(model.Year.Value);
                }
                catch (ArgumentOutOfRangeException)
                {
                    // If an out-of-range year is supplied, surface a user-friendly message.
                    ModelState.AddModelError(nameof(model.Year), "Year must be a positive number.");
                }
            }

            // Return the same view with the updated model and any validation messages.
            return View("Index", model);
        }

        /// <summary>
        /// Handles POST requests for the palindrome-number section of the form.
        /// Calls <see cref="UtilityService.IsPalindromeNumber(int)"/> when a value is supplied.
        /// </summary>
        /// <param name="model">
        /// The <see cref="InputModel"/> containing the number to check and other fields.
        /// </param>
        /// <returns>
        /// The Index view with <see cref="InputModel.IsPalindromeResult"/> populated.
        /// </returns>
        [HttpPost]
        public IActionResult CheckPalindrome(InputModel model)
        {
            // Only evaluate if the user entered a number.
            if (model.PalindromeNumber.HasValue)
            {
                // Act: call the service to determine if the number is a palindrome.
                model.IsPalindromeResult = _utilityService.IsPalindromeNumber(model.PalindromeNumber.Value);
            }

            // Return the same view with the updated palindrome result.
            return View("Index", model);
        }
    }
}
