namespace CoffeShopApi.model
{
    public class Products
    {
        public int id {  get; set; }

        public string Name { get; set; }

        public string Category { get; set; }

        public string Size { get; set; }

        public decimal Price { get; set; }

        public bool IsAvailable { get; set; } = true;

        public string Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
