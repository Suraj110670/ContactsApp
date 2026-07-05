using System.Text.RegularExpressions;

namespace ContactsApp.Services
{
    /// <summary>
    /// Service for validating contact input data.
    /// </summary>
    public partial class ValidationService
    {
        [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
        private static partial Regex EmailRegex();

        [GeneratedRegex(@"^[\d\s\-\(\)\+]+$")]
        private static partial Regex PhoneRegex();

        /// <summary>
        /// Validates an email address format.
        /// </summary>
        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true; // Empty is valid (optional field)

            return EmailRegex().IsMatch(email);
        }

        /// <summary>
        /// Validates a phone number format.
        /// </summary>
        public bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return true; // Empty is valid (optional field)

            // Allow digits, spaces, dashes, parentheses, and plus sign
            return PhoneRegex().IsMatch(phone) && phone.Length >= 7;
        }

        /// <summary>
        /// Validates required fields for a contact.
        /// </summary>
        public bool ValidateRequiredFields(string firstName, string lastName)
        {
            return !string.IsNullOrWhiteSpace(firstName) && !string.IsNullOrWhiteSpace(lastName);
        }

        /// <summary>
        /// Gets a validation error message for a field.
        /// </summary>
        public string GetValidationMessage(string fieldName, string value)
        {
            return fieldName switch
            {
                "Email" when !IsValidEmail(value) => "Please enter a valid email address (e.g., name@example.com)",
                "Phone" when !IsValidPhone(value) => "Please enter a valid phone number (digits, spaces, dashes, parentheses allowed)",
                "FirstName" when string.IsNullOrWhiteSpace(value) => "First name is required",
                "LastName" when string.IsNullOrWhiteSpace(value) => "Last name is required",
                _ => string.Empty
            };
        }
    }
}
