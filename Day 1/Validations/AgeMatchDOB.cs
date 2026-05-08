using Day_1.DTOs;
using Day_1.Model;
using System.ComponentModel.DataAnnotations;

namespace Day_1.Validations
{
    public class AgeMatchDOB: ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var std = (StudentDTO)validationContext.ObjectInstance;

            if (std == null)
                return new ValidationResult("Invalid object.");

            if (std.DateOfBirth > DateTime.Today)
                return new ValidationResult("DOB cannot be in the future.");

            int calculatedAge = DateTime.Today.Year - std.DateOfBirth.Year;


            if (calculatedAge != std.Age)
                return new ValidationResult("Age does not match Date of Birth.");

            return ValidationResult.Success;
        }
    }
}
