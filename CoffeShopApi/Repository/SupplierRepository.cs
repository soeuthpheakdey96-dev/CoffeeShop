using CoffeShopApi.Data;
using CoffeShopApi.DTO;
using CoffeShopApi.model;
using Microsoft.EntityFrameworkCore;

namespace CoffeShopApi.Repository
{
    public class SupplierRepository: ISupplierRepository
    {
        private readonly AppDbContext _dbcontext;

        public SupplierRepository (AppDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<Suppliers> AddAsync(Suppliers supplier)
        {
            _dbcontext.Supplier.AddAsync(supplier);

            await _dbcontext.SaveChangesAsync();

            return supplier;
        }

        public async Task DeleteAsync(Suppliers supplier)
        {
            _dbcontext.Supplier.Remove(supplier);
            await _dbcontext.SaveChangesAsync();
        }

        public async Task<List<Suppliers>> GetActiveAsync()
        {
            return await _dbcontext.Supplier
                .Where(s => s.isActive)
                .ToListAsync();
        }

        public async Task<List<Suppliers>> GetAllAsync()
        {
            return await _dbcontext.Supplier.ToListAsync();
        }

        public async Task<Suppliers?> GetByIdAsync(int id)
        {
            return await _dbcontext.Supplier.FindAsync(id);
        }

        public async Task<List<Suppliers>> GetBySupplyTypeAsync(string supplyType)
        {
            return await _dbcontext.Supplier
                .Where(s => s.SupplyType == supplyType)
                .ToListAsync();
        }

        public async Task UpdateAsync(Suppliers supplier)
        {
            _dbcontext.Supplier.Update(supplier);
            await _dbcontext.SaveChangesAsync();
        }
        public async Task<bool> CompanyNameExistsAsync(string name, int? excludeId = null)
        {
            return await _dbcontext.Supplier
                .AnyAsync(s => s.CompanyName == name && (excludeId == null || s.id != excludeId));
        }

        public async Task<SupplierReportDto> GetSupplyReportAsync()
        {

            var total = await _dbcontext.Supplier.CountAsync();
            var active = await _dbcontext.Supplier.CountAsync(s => s.isActive);

            // Count how many suppliers each SupplyType has
            var byType = await _dbcontext.Supplier
                .GroupBy(s => s.SupplyType)           // put suppliers with the same type in one group
                .Select(g => new SupplyTypeCountDto   // turn each group into one report row
                {
                    SupplyType = g.Key,               // the type name, e.g. "Beans"
                    Count = g.Count()                 // how many suppliers are in that group
                })
                .ToListAsync();                      

            return new SupplierReportDto
            {
                TotalSuppliers = total,
                ActiveSuppliers = active,
                InactiveSuppliers = total - active,
                BySupplyType = byType,
                GeneratedAt = DateTime.UtcNow
            };
        }
    }
}
