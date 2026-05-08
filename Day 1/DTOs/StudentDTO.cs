using Day_1.Model;
using Day_1.Validations;
using System.ComponentModel.DataAnnotations;

namespace Day_1.DTOs
{
    [AgeMatchDOB]
    public class StudentDTO
    {
        public int SSN { get; set; }
        [MinLength(5, ErrorMessage = "Name must be at least 5 characters long.")]
        [MaxLength(12, ErrorMessage = "Name cannot exceed 12 characters.")]
        [RegularExpression(@"^[a-zA-Z]+( [a-zA-Z]+)*$", ErrorMessage = "Name must contain only letters.")]
        public string Name { get; set; }
        [Range(18, 20)]
        public int Age { get; set; }
        public string Address { get; set; }
        public string Image { get; set; }
        [UniqueAttribute]
        [EmailAddress]
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Level Level { get; set; }
        public int DepartmentId { get; set; }

    }
}
