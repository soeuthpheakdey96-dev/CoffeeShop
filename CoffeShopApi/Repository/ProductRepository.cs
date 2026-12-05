using CoffeShopApi.Data;
using CoffeShopApi.DTO;
using CoffeShopApi.model;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace CoffeShopApi.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Products> AddAsync(Products product)
        {
            _context.Product.Add(product);

            await _context.SaveChangesAsync();

            return product;
        }


        public async Task DeleteAsync(Products product)
        {
            _context.Product.Remove(product);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Products>> GetAllAsync()
        {
            return await _context.Product.ToListAsync();
        }

        public async Task<List<Products>> GetByCategoryAsync(string category)
        {
            return await _context.Product.Where(x => x.Category.ToLower() == category.ToLower()).ToListAsync();
        }

        public async Task<Products?> GetByIdAsync(int id)
        {
            return await _context.Product.FindAsync(id);
        }

        public async Task<List<Products>> GetByPriceRangeAsync(decimal min, decimal max)
        {
            return await _context.Product
                .Where(p => p.Price >= min && p.Price <= max)
                .ToListAsync();
        }


        public async Task UpdateAsync(Products product)
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
        {
            return await _context.Product
                .AnyAsync(p => p.Name == name && (excludeId == null || p.id != excludeId));
        }
    }
}
