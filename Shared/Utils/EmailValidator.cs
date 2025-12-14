using System;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Shared.Utils;

public static class EmailValidator
{
    private static readonly EmailAddressAttribute EmailAttribute = new();
    private static readonly Regex SimpleRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    // Quick boolean check for reuse in code
    public static bool IsValid(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        email = email!.Trim();

        // basic structure check
        if (!SimpleRegex.IsMatch(email))
            return false;

        // DataAnnotations built-in check
        if (!EmailAttribute.IsValid(email))
            return false;

        // final parse to ensure no invalid characters
        try
        {
            _ = new MailAddress(email);
            return true;
        }
        catch
        {
            return false;
        }
    }

    // Returns a ValidationResult suitable for manual validation flows
    public static ValidationResult? Validate(string? email, string? memberName = null)
    {
        if (IsValid(email))
            return ValidationResult.Success;

        return new ValidationResult("Invalid email address.", memberName is null ? null : new[] { memberName });
    }

    // Attribute for model properties: [EmailValidator.Attribute]
    public sealed class Attribute : ValidationAttribute
    {
        public Attribute() : base("Invalid email address.") { }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var str = value as string;
            if (EmailValidator.IsValid(str))
                return ValidationResult.Success;

            var member = validationContext?.MemberName;
            return new ValidationResult(ErrorMessage ?? "Invalid email address.", member is null ? null : new[] { member });
        }
    }
}