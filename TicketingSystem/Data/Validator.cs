using System.Text.RegularExpressions;

namespace TicketingSystem.Data
{
    // All format rules in one place
    public static class Validator
    {
        // Person name: letters, spaces, . ' -   (2 to 100 chars). Example: Juan Dela Cruz
        public static bool IsPersonName(string s)
        {
            return Regex.IsMatch(s, @"^[A-Za-z][A-Za-z .'-]{1,99}$");
        }

        // Place or train name: letters, digits, spaces, . ' -   (2 to 100 chars)
        public static bool IsPlaceName(string s)
        {
            return Regex.IsMatch(s, @"^[A-Za-z0-9][A-Za-z0-9 .'-]{1,99}$");
        }

        // Train number: 1 to 3 capital letters, dash, 1 to 4 digits. Example: T-100
        public static bool IsTrainNumber(string s)
        {
            return Regex.IsMatch(s, @"^[A-Z]{1,3}-\d{1,4}$");
        }

        // Philippine mobile: 09171234567 or +639171234567
        public static bool IsPhoneNumber(string s)
        {
            return Regex.IsMatch(s, @"^(09|\+639)\d{9}$");
        }
    }
}