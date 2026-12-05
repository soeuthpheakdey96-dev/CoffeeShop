namespace CoffeShopApi.DTO
{
    public class UpdateProductDto
    {
        public string Name { get; set; }

        public string Category { get; set; }

        public string Size { get; set; }

        public decimal Price { get; set; }

        public bool Available { get; set; } = true;

        public string Description { get; set; }
    }
}
