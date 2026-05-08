using Day_1.DTOs;
using Day_1.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Day_1.Validations
{
    public class UniqueNameAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            string? name = value as string;

            if (string.IsNullOrWhiteSpace(name))
                return new ValidationResult("Name is required.");

            var repo = (IDepartmentInterface)validationContext.GetService(typeof(IDepartmentInterface));
            var dto = (DepartmentDto)validationContext.ObjectInstance ;
            var departments = repo.GetAllAsync(CancellationToken.None).Result;

            var exists = departments.Any(d => d.Name == name && d.Id != dto.Id);

            if (exists)
                return new ValidationResult("Name must be unique.");

            return ValidationResult.Success;
        }
    }
}
