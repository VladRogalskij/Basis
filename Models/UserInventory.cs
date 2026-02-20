namespace Basis.Models
{
    public class UserInventory // shoped item 
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int ShopItemId { get; set; }
        public ShopItem ShopItem { get; set; } = null!;
        public int Quantity { get; set; } = 1;
        public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
    }
}