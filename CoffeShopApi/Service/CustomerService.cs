using CoffeShopApi.DTO;
using CoffeShopApi.Exceptions;
using CoffeShopApi.model;
using CoffeShopApi.Repository;

namespace CoffeShopApi.Service
{
    public class CustomerService: ICustomerService
    {

        private readonly ICustomerRepository _customerRepo;

        public CustomerService(ICustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
        }

        public async Task<Customers> AddAsync(CreateCustomerDto dto)
        {
            var phone = dto.Phone.Trim();

            if (dto.DateOfBirth > DateTime.UtcNow)
                throw new InvalidOperationException("Date of birth cannot be in the future.");

            if (await _customerRepo.ExistsByPhoneAsync(phone))
                throw new ConflictException("A customer with this phone number already exists.");

            var customer = new Customers
            {
                FullName = dto.FullName.Trim(),
                Phone = phone,
                Email = dto.Email.Trim(),
                DateOfBirth = dto.DateOfBirth,
                LoyaltyPoints = 0,
                Tier = CalculateTier(0)
            };

            return await _customerRepo.AddAsync(customer);
        }

        public async Task<Customers?> AddPointsAsync(int id, AddPointsDto dto)
        {
            var customer = await _customerRepo.GetByIdAsync(id);

            if (customer == null)
                return null;

            // 1 point per $1 spent, rounded down
            customer.LoyaltyPoints += (int)Math.Floor(dto.AmountSpent);
            customer.Tier = CalculateTier(customer.LoyaltyPoints);

            await _customerRepo.UpdateAsync(customer);
            return customer;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var customer = await _customerRepo.GetByIdAsync(id);

            if (customer == null)
                return false;

            await _customerRepo.DeleteAsync(customer);
            return true;
        }

        public async Task<List<Customers>> GetAllAsync()
        {
            return await _customerRepo.GetAllAsync();
        }

        public async Task<Customers?> GetByIdAsync(int id)
        {
            var cus = await _customerRepo.GetByIdAsync(id);

            if (cus == null)
                return null;
            return cus;
        }

        public async Task<Customers?> GetByPhoneAsync(string phone)
        {
            var cus = await _customerRepo.GetByPhoneAsync(phone);

            if (cus == null)
                return null;

            return cus;
        }

        public async Task<List<Customers>> GetTopAsync(int count)
        {
            return await _customerRepo.GetTopByLoyaltyPointsAsync(count);

        }

        public async Task<Customers?> RedeemPointsAsync(int id, RedeemPointsDto dto)
        {
            var customer = await _customerRepo.GetByIdAsync(id);

            if (customer == null)
                return null;

            if (dto.Points > customer.LoyaltyPoints)
                throw new InvalidOperationException("Not enough loyalty points.");

            customer.LoyaltyPoints -= dto.Points;
            customer.Tier = CalculateTier(customer.LoyaltyPoints);

            await _customerRepo.UpdateAsync(customer);
            return customer;
        }

        public async Task<Customers?> UpdateAsync(int id, UpdateCustomerDto dto)
        {
            var customer = await _customerRepo.GetByIdAsync(id);

            if (customer == null)
                return null;

            if (dto.DateOfBirth > DateTime.UtcNow)
                throw new InvalidOperationException("Date of birth cannot be in the future.");

            var phone = dto.Phone.Trim();

            if (await _customerRepo.ExistsByPhoneAsync(phone, id))
                throw new InvalidOperationException("A customer with this phone number already exists.");

            customer.FullName = dto.FullName.Trim();
            customer.Phone = phone;
            customer.Email = dto.Email.Trim();
            customer.DateOfBirth = dto.DateOfBirth;

            await _customerRepo.UpdateAsync(customer);

            return customer;
        }

        private static string CalculateTier(int points) => points switch
        {
            >= 500 => "Platinum",
            >= 100 => "Gold",
            _ => "Silver"
        };
    }
    
}
