using CoffeShopApi.DTO;
using CoffeShopApi.model;

namespace CoffeShopApi.Service
{
    public interface ICustomerService
    {
        Task<List<Customers>> GetAllAsync();
        Task<Customers?> GetByIdAsync(int id);
        Task<Customers?> GetByPhoneAsync(string phone);
        Task<List<Customers>> GetTopAsync(int count);
        Task<Customers> AddAsync(CreateCustomerDto dto);
        Task<Customers?> UpdateAsync(int id, UpdateCustomerDto dto);
        Task<bool> DeleteAsync(int id);
        Task<Customers?> AddPointsAsync(int id, AddPointsDto dto);
        Task<Customers?> RedeemPointsAsync(int id, RedeemPointsDto dto);
    }
}
