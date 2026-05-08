namespace Day_1.Model
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ExpiresAt { get; set; }

        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
        public bool IsRevoked { get; set; } = false;
        public bool IsValid => !IsExpired && !IsRevoked;
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
    }
}
