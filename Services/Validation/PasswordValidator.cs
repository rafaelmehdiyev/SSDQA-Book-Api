using System.Text.RegularExpressions;

namespace BookApi.Services.Validation;

public static class PasswordValidator
{
    private static readonly Regex PasswordRegex = new(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        RegexOptions.Compiled
    );

    public static bool IsValidPassword(string password)
    {
        return PasswordRegex.IsMatch(password);
    }

    public static (bool IsValid, string ErrorMessage) ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            return (false, "Password is required");
        }

        if (password.Length < 8)
        {
            return (false, "Password must be at least 8 characters long");
        }

        if (!Regex.IsMatch(password, @"[a-z]"))
        {
            return (false, "Password must contain at least one lowercase letter");
        }

        if (!Regex.IsMatch(password, @"[A-Z]"))
        {
            return (false, "Password must contain at least one uppercase letter");
        }

        if (!Regex.IsMatch(password, @"\d"))
        {
            return (false, "Password must contain at least one digit");
        }

        if (!Regex.IsMatch(password, @"[@$!%*?&]"))
        {
            return (false, "Password must contain at least one special character (@$!%*?&)");
        }

        return (true, string.Empty);
    }

    public static List<string> ValidatePasswordAllErrors(string password)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(password))
        {
            errors.Add("Password is required");
            return errors; 
        }

        if (password.Length < 8)
            errors.Add("Password must be at least 8 characters long");

        if (!Regex.IsMatch(password, @"[a-z]"))
            errors.Add("Password must contain at least one lowercase letter");

        if (!Regex.IsMatch(password, @"[A-Z]"))
            errors.Add("Password must contain at least one uppercase letter");

        if (!Regex.IsMatch(password, @"\d"))
            errors.Add("Password must contain at least one digit");

        if (!Regex.IsMatch(password, @"[@$!%*?&]"))
            errors.Add("Password must contain at least one special character (@$!%*?&)");

        return errors;
    }
}
