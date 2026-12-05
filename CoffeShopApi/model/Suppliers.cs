using Microsoft.AspNetCore.Hosting.Server;

namespace CoffeShopApi.model
{
    public class Suppliers
    {
        public int id {  get; set; }

        public string CompanyName { get; set; }

        public string ContactPerson {  get; set; }

        public string phone {  get; set; }

        public string SupplyType { get; set; }

        public string Address { get; set; }

        public bool isActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
