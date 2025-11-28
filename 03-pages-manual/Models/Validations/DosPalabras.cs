using System.ComponentModel.DataAnnotations;

namespace _03_pages_manual.Models.Validations
{
    public class DosPalabras : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if(value == null)
            {
                return ValidationResult.Success;
            }
            if(string.IsNullOrEmpty(value?.ToString()))
            {
                return ValidationResult.Success;
            }
            if (value?.ToString().Split(' ').Length < 2) {
                return new ValidationResult(
                    $"El campo {validationContext.DisplayName} debe tener al menos dos palabras"); // se obtiene el cmapo del siplay
            }
            return ValidationResult.Success;
        }
    }
}
