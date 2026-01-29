using System.Text.RegularExpressions;

namespace InventoryManager.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
                return emailRegex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return true; // Phone is optional

            // Remove all non-digit characters
            var digitsOnly = Regex.Replace(phoneNumber, @"\D", "");
            
            // Check if it's between 10-15 digits
            return digitsOnly.Length >= 10 && digitsOnly.Length <= 15;
        }

        public static bool IsValidSKU(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
                return false;

            // SKU should be alphanumeric, 3-50 characters
            var skuRegex = new Regex(@"^[A-Za-z0-9]{3,50}$");
            return skuRegex.IsMatch(sku);
        }

        public static bool IsValidBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return true; // Barcode is optional

            // Barcode should be numeric, 8-20 digits
            var barcodeRegex = new Regex(@"^\d{8,20}$");
            return barcodeRegex.IsMatch(barcode);
        }

        public static bool IsValidPrice(decimal price)
        {
            return price >= 0 && price <= 999999.99m;
        }

        public static bool IsValidQuantity(int quantity)
        {
            return quantity >= 0 && quantity <= 999999;
        }

        public static bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            // Username: 3-50 characters, alphanumeric and underscore only
            var usernameRegex = new Regex(@"^[A-Za-z0-9_]{3,50}$");
            return usernameRegex.IsMatch(username);
        }

        public static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            // Name: 1-100 characters, letters, spaces, hyphens, apostrophes
            var nameRegex = new Regex(@"^[A-Za-z\s\-']{1,100}$");
            return nameRegex.IsMatch(name);
        }

        public static string FormatPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return string.Empty;

            // Remove all non-digit characters
            var digitsOnly = Regex.Replace(phoneNumber, @"\D", "");

            // Format based on length
            return digitsOnly.Length switch
            {
                10 => $"({digitsOnly[..3]}) {digitsOnly.Substring(3, 3)}-{digitsOnly.Substring(6, 4)}",
                11 when digitsOnly.StartsWith("1") => $"+1 ({digitsOnly.Substring(1, 3)}) {digitsOnly.Substring(4, 3)}-{digitsOnly.Substring(7, 4)}",
                _ => phoneNumber // Return original if can't format
            };
        }

        public static string SanitizeInput(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Remove potentially dangerous characters
            return input.Trim()
                       .Replace("<", "&lt;")
                       .Replace(">", "&gt;")
                       .Replace("&", "&amp;")
                       .Replace("\"", "&quot;")
                       .Replace("'", "&#x27;");
        }

        public static List<string> ValidateProduct(string name, string sku, decimal sellingPrice, int categoryId, int supplierId)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(name))
                errors.Add("Product name is required");
            else if (name.Length > 100)
                errors.Add("Product name cannot exceed 100 characters");

            if (!IsValidSKU(sku))
                errors.Add("SKU must be 3-50 alphanumeric characters");

            if (!IsValidPrice(sellingPrice))
                errors.Add("Selling price must be between 0 and 999,999.99");

            if (categoryId <= 0)
                errors.Add("Please select a category");

            if (supplierId <= 0)
                errors.Add("Please select a supplier");

            return errors;
        }

        public static List<string> ValidateSupplier(string name, string? email, string? phone)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(name))
                errors.Add("Supplier name is required");
            else if (name.Length > 100)
                errors.Add("Supplier name cannot exceed 100 characters");

            if (!string.IsNullOrEmpty(email) && !IsValidEmail(email))
                errors.Add("Please enter a valid email address");

            if (!string.IsNullOrEmpty(phone) && !IsValidPhoneNumber(phone))
                errors.Add("Please enter a valid phone number");

            return errors;
        }

        public static List<string> ValidateUser(string username, string email, string firstName, string lastName)
        {
            var errors = new List<string>();

            if (!IsValidUsername(username))
                errors.Add("Username must be 3-50 characters, alphanumeric and underscore only");

            if (!IsValidEmail(email))
                errors.Add("Please enter a valid email address");

            if (!IsValidName(firstName))
                errors.Add("First name is required and must contain only letters");

            if (!IsValidName(lastName))
                errors.Add("Last name is required and must contain only letters");

            return errors;
        }
    }
}