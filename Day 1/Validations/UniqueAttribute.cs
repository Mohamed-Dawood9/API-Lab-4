using Day_1.DTOs;
using Day_1.Interfaces;
using Day_1.Model;
using Day_1.Repository;
using System.ComponentModel.DataAnnotations;

namespace Day_1.Validations
{
    public class UniqueAttribute : ValidationAttribute
    {
       
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            string? email = value as string;
           

            if (email == null)
                return new ValidationResult("Email is required.");

            var student = validationContext.ObjectInstance as StudentDTO;

            var repo = (IStudentInterface?)
                validationContext.GetService(typeof(IStudentInterface));

            var students = repo.GetAllAsync(CancellationToken.None).Result;
            var existingStudent = students.FirstOrDefault(s => s.Email == email);
            //lw el student mwgod
            if (student.SSN == 0)
            {
                if (existingStudent != null)
                    return new ValidationResult("Email must be unique.");
            }
            else
            {
                //lw h3ml update 
                if (existingStudent != null && existingStudent.SSN != student.SSN)
                    return new ValidationResult("Email must be unique.");
            }

            return ValidationResult.Success;

        }

    }
}
