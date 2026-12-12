
using SimpleCRM.Application.DTOs.Customer;
using SimpleCRM.Application.Interfaces;
using SimpleCRM.Application.Interfaces.Repositories;

namespace SimpleCRM.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }
    public Task<IReadOnlyList<CustomerDto>> GetAllAsync(
    bool includeInactive = false,
    string? searchTerm = null)
    {
        return _customerRepository.GetAllAsync(
            includeInactive,
            searchTerm);
    }
    public async Task<int> CreateAsync(CreateCustomerDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (string.IsNullOrWhiteSpace(dto.FullName))
            throw new ArgumentException("Customer name is required.");

        if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
            throw new ArgumentException("Phone number is required.");

        return await _customerRepository.CreateAsync(dto);
    }

    public Task<CustomerDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid customer ID.");

        return _customerRepository.GetByIdAsync(id);
    }

    
    public async Task<bool> UpdateAsync(UpdateCustomerDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (dto.Id <= 0)
            throw new ArgumentException("Invalid customer ID.");

        if (string.IsNullOrWhiteSpace(dto.FullName))
            throw new ArgumentException("Customer name is required.");

        if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
            throw new ArgumentException("Phone number is required.");

        return await _customerRepository.UpdateAsync(dto);
    }

    public async Task<bool> SetActiveAsync(int id, bool isActive)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid customer ID.");

        return await _customerRepository.SetActiveAsync(id, isActive);
    }
}
