using System.ComponentModel.DataAnnotations;

namespace CoffeShopApi.DTO
{
    public class CreateSupplierDto
    {
        //public string CompanyName { get; set; }

        //public string ContactPerson { get; set; }

        //public string SupplyType { get; set; }

        //public string Address { get; set; }

        //public bool isActive { get; set; } = true;

        [Required, MaxLength(150)]
        public string CompanyName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string ContactPerson { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string phone { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Beans|Milk|Packaging|Bakery)$",
            ErrorMessage = "SupplyType must be one of: Beans, Milk, Packaging, Bakery.")]
        public string SupplyType { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Address { get; set; }

        public bool isActive { get; set; } = true;
    }
}
