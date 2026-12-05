namespace CoffeShopApi.model
{
    public class Customers
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public int LoyaltyPoints { get; set; } = 0;

        public string Tier { get; set; } = "Silver";

        public DateTime DateOfBirth { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
