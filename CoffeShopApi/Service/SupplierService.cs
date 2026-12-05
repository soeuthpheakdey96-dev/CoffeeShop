using CoffeShopApi.DTO;
using CoffeShopApi.Exceptions;
using CoffeShopApi.model;
using CoffeShopApi.Repository;

namespace CoffeShopApi.Service
{
    public class SupplierService : ISupplierService
    {
        private static readonly string[] AllowedTypes = { "Beans", "Milk", "Packaging", "Bakery" };

        private readonly ISupplierRepository _supplierRepository;

        public SupplierService(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }
        public async Task DeleteAsync(int id)
        {
            var sup = await _supplierRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Supplier with id {id} was not found.");

            if (sup.isActive)
                throw new ConflictException("Cannot delete an active supplier. Set it to inactive first.");

            await _supplierRepository.DeleteAsync(sup);
        }
        public async Task<Suppliers> AddAsync(CreateSupplierDto dto)
        {
            var supplyType = NormalizeSupplyType(dto.SupplyType);

            if (await _supplierRepository.CompanyNameExistsAsync(dto.CompanyName))
                throw new ConflictException($"A supplier named '{dto.CompanyName}' already exists.");

            var sup = new Suppliers
            {
                CompanyName = dto.CompanyName,
                ContactPerson = dto.ContactPerson,
                phone = dto.phone,
                SupplyType = supplyType,
                Address = dto.Address,
                isActive = dto.isActive,
                CreatedAt = DateTime.UtcNow
            };

            return await _supplierRepository.AddAsync(sup);
        }


        public async Task<List<Suppliers>> GetActiveAsync()
        {
            return await _supplierRepository.GetActiveAsync();
        }

        public async Task<List<Suppliers>> GetAllAsync()
        {
            return await _supplierRepository.GetAllAsync();
        }

        public async Task<Suppliers> GetByIdAsync(int id)
        {
            return await _supplierRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Supplier with id {id} was not found.");
        }

        public async Task<List<Suppliers>> GetBySupplyTypeAsync(string supplyType)
        {
            var normalized = NormalizeSupplyType(supplyType);
            return await _supplierRepository.GetBySupplyTypeAsync(normalized);
        }

        public async Task<Suppliers> UpdateAsync(int id, UpdateSupplierDto dto)
        {
            var sup = await _supplierRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Supplier with id {id} was not found.");

            var supplyType = NormalizeSupplyType(dto.SupplyType);

            if (await _supplierRepository.CompanyNameExistsAsync(dto.CompanyName, id))
                throw new ConflictException($"A supplier named '{dto.CompanyName}' already exists.");

            sup.CompanyName = dto.CompanyName;
            sup.ContactPerson = dto.ContactPerson;
            sup.phone = dto.phone;
            sup.SupplyType = supplyType;
            sup.Address = dto.Address;
            sup.isActive = dto.isActive;
            // CreatedAt is intentionally not touched

            await _supplierRepository.UpdateAsync(sup);
            return sup;
        }

        private static string NormalizeSupplyType(string supplyType)
        {
            var match = AllowedTypes.FirstOrDefault(t =>
                t.Equals(supplyType, StringComparison.OrdinalIgnoreCase));

            return match
                ?? throw new BadRequestException("Invalid supply type. Allowed: Beans, Milk, Packaging, Bakery.");
        }

        public async Task<SupplierReportDto> GetReportAsync()
        {
            return await _supplierRepository.GetSupplyReportAsync();
        }
    }
}