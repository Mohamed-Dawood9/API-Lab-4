using Microsoft.AspNetCore.Identity;

namespace Day_1.Model
{
    public class AppUser:IdentityUser
    {

        public string FullName { get; set; }
        public List<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
