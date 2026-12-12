
using SimpleCRM.Application.DTOs.CustomerRequest;

namespace SimpleCRM.Application.Interfaces;

public interface ICustomerRequestService
{
    Task<int> CreateAsync(
        CreateCustomerRequestDto dto,
        string createdByUserId);

    Task<CustomerRequestDto?> GetByIdAsync(int id);

    Task<IReadOnlyList<CustomerRequestDto>> GetByCustomerIdAsync(
        int customerId);

    Task<IReadOnlyList<CustomerRequestDto>> GetByUserIdAsync(
        string userId);

    Task<IReadOnlyList<CustomerRequestDto>> GetAllAsync();

    Task<bool> UpdateStatusAsync(UpdateRequestStatusDto dto);
}
