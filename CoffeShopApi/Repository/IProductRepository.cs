using CoffeShopApi.DTO;
using CoffeShopApi.model;

namespace CoffeShopApi.Repository
{
    public interface IProductRepository
    {
        Task<List<Products>> GetAllAsync();

        Task<Products?> GetByIdAsync(int id);

        Task<List<Products>> GetByCategoryAsync(string category);

        Task<List<Products>> GetByPriceRangeAsync(decimal min, decimal max);

        Task<Products> AddAsync(Products product);

        //Task<bool> UpdateAsync(int id, Products product);
        Task UpdateAsync(Products product);
        //Task<bool> DeleteAsync(int id);

        Task DeleteAsync(Products product);

        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    }
}
