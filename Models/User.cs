namespace Basis.Models
{

    public class User
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public required string Email { get; set; }

        public required string PasswordHash { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public UserStats Stats { get; set; } = null!;

        public ICollection<UserInventory> Inventory { get; set; } = new List<UserInventory>();
        public ICollection<UserResult> Results { get; set; } = new List<UserResult>();
    }
}