
using SimpleCRM.Application.DTOs.Customer;

namespace SimpleCRM.Application.Interfaces;

public interface ICustomerService
{
    Task<int> CreateAsync(CreateCustomerDto dto);

    Task<CustomerDto?> GetByIdAsync(int id);

    Task<IReadOnlyList<CustomerDto>> GetAllAsync(
        bool includeInactive = false,
        string? searchTerm = null);

    Task<bool> UpdateAsync(UpdateCustomerDto dto);

    Task<bool> SetActiveAsync(int id, bool isActive);
}
