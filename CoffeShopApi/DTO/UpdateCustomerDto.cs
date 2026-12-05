using System.ComponentModel.DataAnnotations;

namespace CoffeShopApi.DTO
{
    public class UpdateCustomerDto
    {
        //public string FullName { get; set; }

        //public string Phone { get; set; }

        //public string Email { get; set; }

        //public int LoyaltyPoints { get; set; } = 0;

        //public string Tier { get; set; }

        //public DateTime DateOfBirth { get; set; }
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }
    }

    public class AddPointsDto
    {
        [Range(typeof(decimal), "0.01", "100000")]
        public decimal AmountSpent { get; set; }
    }

    public class RedeemPointsDto
    {
        [Range(1, int.MaxValue)]
        public int Points { get; set; }
    }
}
