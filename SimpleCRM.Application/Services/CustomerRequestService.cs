
using SimpleCRM.Application.DTOs.CustomerRequest;
using SimpleCRM.Application.Interfaces;
using SimpleCRM.Application.Interfaces.Repositories;

namespace SimpleCRM.Application.Services;

public class CustomerRequestService : ICustomerRequestService
{
    private readonly ICustomerRequestRepository _requestRepository;

    public CustomerRequestService(
        ICustomerRequestRepository requestRepository)
    {
        _requestRepository = requestRepository;
    }

    public async Task<int> CreateAsync(
        CreateCustomerRequestDto dto,
        string createdByUserId)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (dto.CustomerId <= 0)
            throw new ArgumentException("Invalid customer ID.");

        if (string.IsNullOrWhiteSpace(createdByUserId))
            throw new ArgumentException("Registering user is required.");

        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Request title is required.");

        if (string.IsNullOrWhiteSpace(dto.Description))
            throw new ArgumentException("Request description is required.");

        return await _requestRepository.CreateAsync(
            dto,
            createdByUserId);
    }

    public Task<CustomerRequestDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid request ID.");

        return _requestRepository.GetByIdAsync(id);
    }

    public Task<IReadOnlyList<CustomerRequestDto>> GetByCustomerIdAsync(
        int customerId)
    {
        if (customerId <= 0)
            throw new ArgumentException("Invalid customer ID.");

        return _requestRepository.GetByCustomerIdAsync(customerId);
    }

    public Task<IReadOnlyList<CustomerRequestDto>> GetByUserIdAsync(
        string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID is required.");

        return _requestRepository.GetByUserIdAsync(userId);
    }

    public Task<IReadOnlyList<CustomerRequestDto>> GetAllAsync()
    {
        return _requestRepository.GetAllAsync();
    }

    public async Task<bool> UpdateStatusAsync(
        UpdateRequestStatusDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (dto.RequestId <= 0)
            throw new ArgumentException("Invalid request ID.");

        var validStatuses = new[]
        {
            "New",
            "InProgress",
            "WaitingForCustomer",
            "Resolved",
            "Closed"
        };

        if (!validStatuses.Contains(dto.Status))
            throw new ArgumentException("Invalid request status.");

        return await _requestRepository.UpdateStatusAsync(dto);
    }
}
