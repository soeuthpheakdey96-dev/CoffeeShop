using CoffeShopApi.Data;
using CoffeShopApi.model;
using Microsoft.EntityFrameworkCore;

namespace CoffeShopApi.Repository
{
    public class CustomerRepository: ICustomerRepository
    {
        private readonly AppDbContext _dbcontext;

        public CustomerRepository (AppDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<Customers> AddAsync(Customers customer)
        {
            _dbcontext.Customer.Add(customer);

            await _dbcontext.SaveChangesAsync();

            return customer;
        }

        public async Task DeleteAsync(Customers customer)
        {
            _dbcontext.Customer.Remove(customer);
            await _dbcontext.SaveChangesAsync();
        }

        public async Task<bool> ExistsByPhoneAsync(string phone, int? excludeId = null)
        {
            return await _dbcontext.Customer.AnyAsync(c => c.Phone == phone && (excludeId == null || c.Id != excludeId));

        }

        public async Task<List<Customers>> GetAllAsync()
        {
            return await _dbcontext.Customer.ToListAsync();
        }

        public async Task<Customers?> GetByIdAsync(int id)
        {
            return await _dbcontext.Customer.FindAsync(id);
        }

        public async Task<Customers?> GetByPhoneAsync(string phone)
        {
            return await _dbcontext.Customer.FirstOrDefaultAsync(c => c.Phone == phone);
        }

        public async Task<List<Customers>> GetTopByLoyaltyPointsAsync(int count)
        {
            return await _dbcontext.Customer
                .OrderByDescending(c => c.LoyaltyPoints)
                .Take(count)
                .ToListAsync();
        }

        public async Task UpdateAsync(Customers customer)
        {
            await _dbcontext.SaveChangesAsync();
        }
    }
}
