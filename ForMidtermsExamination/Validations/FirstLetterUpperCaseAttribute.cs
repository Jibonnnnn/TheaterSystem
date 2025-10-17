using System.ComponentModel.DataAnnotations;

namespace ForMidtermsExamination.Validations
{
    public class FirstLetterUpperCaseAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            //Gets the first letter character which should not be null or empty
            var firstLetterChar = value.ToString()![0];
            //converts to string
            var firstLetter = firstLetterChar.ToString();

            if (firstLetter != firstLetter.ToUpper())
            {
                return new ValidationResult("The first letter must be uppercase.");
            }

            return ValidationResult.Success;
        }
    }
}
