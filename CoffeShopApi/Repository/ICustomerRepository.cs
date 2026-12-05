using CoffeShopApi.model;

namespace CoffeShopApi.Repository
{
    public interface ICustomerRepository
    {
        Task<List<Customers>> GetAllAsync();
        Task<Customers?> GetByIdAsync(int id);
        Task<Customers?> GetByPhoneAsync(string phone);
        Task<List<Customers>> GetTopByLoyaltyPointsAsync(int count);
        Task<bool> ExistsByPhoneAsync(string phone, int? excludeId = null);
        Task<Customers> AddAsync(Customers customer);
        Task UpdateAsync(Customers customer);
        Task DeleteAsync(Customers customer);
    }
}
