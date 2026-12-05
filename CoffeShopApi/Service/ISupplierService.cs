using CoffeShopApi.DTO;
using CoffeShopApi.model;

namespace CoffeShopApi.Service
{
    public interface ISupplierService
    {
        Task<List<Suppliers>> GetAllAsync();
        Task<Suppliers?> GetByIdAsync(int id);
        Task<List<Suppliers>?> GetBySupplyTypeAsync(string supplyType);
        Task<List<Suppliers>> GetActiveAsync();
        Task<Suppliers> AddAsync(CreateSupplierDto dto);
        Task<Suppliers?> UpdateAsync(int id, UpdateSupplierDto dto);
        Task DeleteAsync(int id);
        Task<SupplierReportDto> GetReportAsync();
    }
}
