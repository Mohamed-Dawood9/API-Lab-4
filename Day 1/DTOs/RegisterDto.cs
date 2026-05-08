using System.ComponentModel.DataAnnotations;

namespace Day_1.DTOs
{
    public class RegisterDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }


        public string Email { get; set; }
        public string Password { get; set; }

        [Compare("Password", ErrorMessage = "Should be identical")]
        public string ConfirmPassword { get; set; }
    }
}
