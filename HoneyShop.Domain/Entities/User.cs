

namespace HoneyShop.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = default!;
        public string NormalizedEmail { get; set; } = default!; // để unique + query nhanh

        public string PasswordHash { get; set; } = default!;
        public string PasswordSalt { get; set; } = default!;

        public string FullName { get; set; } = default!;
        public string Role { get; set; } = "Customer"; // "Admin" | "Customer"

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginUtc { get; set; }

        // Navigation
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
