using CoffeShopApi.DTO;
using CoffeShopApi.Exceptions;
using CoffeShopApi.model;
using CoffeShopApi.Repository;
using System.Drawing;

namespace CoffeShopApi.Service
{
    public class ProductService : IProductService
    {
        private static readonly string[] DrinkCategories = { "Coffee", "Tea", "Smoothie" }; 
        private static readonly string[] AllowedSizes = { "Small", "Medium", "Large" };      

        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<Products> AddAsync(CreateProductDto product)
        {
            var name = product.Name.Trim();

            ValidateSize(product.Category, product.Size);

            if (await _repository.ExistsByNameAsync(name))
                throw new InvalidOperationException("A product with this name already exists.");

            var pro = new Products
            {
                Name = product.Name,
                Category = product.Category,
                Size = product.Size,
                Price = product.Price,
                IsAvailable = product.IsAvailable,
                Description = product.Description,

            };

            await _repository.AddAsync(pro);

            return pro;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);

            if (entity == null)
                return false;

            await _repository.DeleteAsync(entity);

            return true;
        }

        public async Task<List<Products>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<List<Products>> GetByCategoryAsync(string category)
        {
            var products = await _repository.GetByCategoryAsync(category);

            return products.Count == 0 ? null : products;
        }

        public async Task<Products?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return null;

            return product;
        }

        public async Task<List<Products>> GetByPriceRangeAsync(decimal min, decimal max)
        {
            if (min < 0 || max < 0 || min > max)
                return null; // invalid range

            var products = await _repository.GetByPriceRangeAsync(min, max);

            return products.Count == 0 ? null : products;
        }

        public async Task<Products?> UpdateAsync(int id, UpdateProductDto product)
        {
            var entity = await _repository.GetByIdAsync(id);

            if (entity == null)
                return null;

            entity.Name = product.Name;
            entity.Category = product.Category;
            entity.Size = product.Size;
            entity.Price = product.Price;
            entity.Description = product.Description;

            await _repository.UpdateAsync(entity);

            return entity;
        }

        private static void ValidateSize(string category, string? size)
        {
            bool isDrink = DrinkCategories.Contains(category, StringComparer.OrdinalIgnoreCase);

            if (isDrink)
            {
                if (string.IsNullOrWhiteSpace(size))
                    throw new BadRequestException("Size is required for drinks.");

                if (!AllowedSizes.Contains(size, StringComparer.OrdinalIgnoreCase))
                    throw new BadRequestException("Invalid size. Allowed: Small, Medium, Large.");
            }
            else if (!string.IsNullOrWhiteSpace(size))
            {
                throw new BadRequestException("Size is only allowed for drink products.");
            }
        }
    }
}
