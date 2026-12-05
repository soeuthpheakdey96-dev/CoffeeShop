using CoffeShopApi.DTO;
using CoffeShopApi.model;

namespace CoffeShopApi.Service
{
    public interface IProductService
    {
        Task<List<Products>> GetAllAsync();

        Task<Products?> GetByIdAsync(int id);

        Task<List<Products>> GetByCategoryAsync(string category);

        Task<List<Products>> GetByPriceRangeAsync(decimal min, decimal max);

        Task<Products> AddAsync(CreateProductDto product);

        Task<Products?> UpdateAsync(int id, UpdateProductDto product);
        //Task UpdateAsync(int id,UpdateProductDto product);
        Task<bool> DeleteAsync(int id);

        //Task DeleteAsync(Products product);
    }
}
