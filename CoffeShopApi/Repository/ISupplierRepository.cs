using CoffeShopApi.DTO;
using CoffeShopApi.model;

namespace CoffeShopApi.Repository
{
    public interface ISupplierRepository
    {
        Task<List<Suppliers>> GetAllAsync();
        Task<Suppliers?> GetByIdAsync(int id);
        Task<List<Suppliers>> GetBySupplyTypeAsync(string supplyType);
        Task<List<Suppliers>> GetActiveAsync();
        Task<Suppliers> AddAsync(Suppliers supplier);
        Task UpdateAsync(Suppliers supplier);
        Task DeleteAsync(Suppliers supplier);
        Task<bool> CompanyNameExistsAsync(string name, int? excludeId = null);
        Task<SupplierReportDto> GetSupplyReportAsync();


    }
}
