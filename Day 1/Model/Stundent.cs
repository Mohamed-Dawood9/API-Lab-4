using Day_1.Validations;
using System.ComponentModel.DataAnnotations;

namespace Day_1.Model
{
    
    public class Student
    {
        public int SSN { get; set; }
        
        public string Name { get; set; }
       
        public int Age { get; set; }
        public string Address { get; set; }
        public string Image { get; set; }
        
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Level Level { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }
    }
}
