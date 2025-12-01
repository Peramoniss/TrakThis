using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

//ASP.NET Identity já permite fazer essa validação, mas quis criar assim para testar validações customizadas

public class PasswordValidation : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return new ValidationResult("Password is required.");
        }

        string password = value.ToString()!; //! 

        if (password.Length < 8 || !Regex.IsMatch(password, @"[A-Z]") || !Regex.IsMatch(password, @"[a-z]") || !Regex.IsMatch(password, @"[0-9]") || !Regex.IsMatch(password, @"[\W_]"))
            return new ValidationResult("Password must be at least 8 characters long, contain at least one uppercase letter, one number and one special character.");
            //return new ValidationResult("Password must be at least 8 characters long.");
            

        if (!Regex.IsMatch(password, @"[A-Z]")) //se não encontrar (!) qualquer expressão com uma letra maiúscula
            return new ValidationResult("Password must contain at least one uppercase letter.");

        if (!Regex.IsMatch(password, @"[a-z]"))
            return new ValidationResult("Password must contain at least one lowercase letter.");

        if (!Regex.IsMatch(password, @"[0-9]"))
            return new ValidationResult("Password must contain at least one number.");

        if (!Regex.IsMatch(password, @"[\W_]"))  // procira por qualquer caracter especial
            return new ValidationResult("Password must contain at least one special character.");

        return ValidationResult.Success;
    }
}