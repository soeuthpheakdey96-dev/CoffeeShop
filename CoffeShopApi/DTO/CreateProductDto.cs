using System.ComponentModel.DataAnnotations;

namespace CoffeShopApi.DTO
{
    public class CreateProductDto
    {
        //public string Name { get; set; }

        //public string Category { get; set; }

        //public string Size { get; set; }

        //public decimal Price { get; set; }

        //public bool Available { get; set; } = true;

        //public string Description { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Coffee|Tea|Smoothie|Bakery)$",
            ErrorMessage = "Category must be Coffee, Tea, Smoothie, or Bakery.")]
        public string Category { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(S|M|L|N/A)$",
            ErrorMessage = "Size must be S, M, L, or N/A.")]
        public string Size { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.50", "20.00")]
        public decimal Price { get; set; }

        public bool IsAvailable { get; set; } = true;

        [MaxLength(300)]
        public string? Description { get; set; }
    }
}
