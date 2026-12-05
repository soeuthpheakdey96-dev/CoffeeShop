namespace CoffeShopApi.DTO
{
    public class SupplierReportDto
    {
        public int TotalSuppliers { get; set; }


        public int ActiveSuppliers { get; set; }


        public int InactiveSuppliers { get; set; }


        public List<SupplyTypeCountDto> BySupplyType { get; set; } = new();

        public DateTime GeneratedAt { get; set; }
    }

    // One row of the breakdown: "Beans = 2"
    public class SupplyTypeCountDto
    {
        public string SupplyType { get; set; } = string.Empty;

        public int Count { get; set; }
    }
}
