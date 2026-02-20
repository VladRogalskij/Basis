namespace Basis.Models
{
    public class ShopItem
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public required string Type { get; set; }   // heart, skin, bonus, etc
        public required string Description { get; set; }
        public int Price { get; set; }
    }
}