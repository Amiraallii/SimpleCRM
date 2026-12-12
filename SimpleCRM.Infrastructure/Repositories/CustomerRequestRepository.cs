
using Microsoft.EntityFrameworkCore;
using SimpleCRM.Application.DTOs.CustomerRequest;
using SimpleCRM.Application.Interfaces.Repositories;
using SimpleCRM.Infrastructure.Persistence;
using SimpleCRM.Infrastructure.Persistence.Entities;

namespace SimpleCRM.Infrastructure.Repositories;

public class CustomerRequestRepository : ICustomerRequestRepository
{
    private readonly ApplicationDbContext _context;

    public CustomerRequestRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateAsync(
        CreateCustomerRequestDto dto,
        string createdByUserId)
    {
        var customerExists = await _context.Customers
            .AnyAsync(x => x.Id == dto.CustomerId && x.IsActive);

        if (!customerExists)
            throw new InvalidOperationException(
                "Customer does not exist or is inactive.");

        var userExists = await _context.Users
            .AnyAsync(x => x.Id == createdByUserId && x.IsActive);

        if (!userExists)
            throw new InvalidOperationException(
                "Registering user does not exist or is inactive.");

        var request = new CustomerRequest
        {
            CustomerId = dto.CustomerId,
            CreatedByUserId = createdByUserId,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Status = RequestStatus.New
        };

        _context.CustomerRequests.Add(request);

        await _context.SaveChangesAsync();

        return request.Id;
    }

    public async Task<CustomerRequestDto?> GetByIdAsync(int id)
    {
        return await ProjectRequests()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<IReadOnlyList<CustomerRequestDto>>
        GetByCustomerIdAsync(int customerId)
    {
        return await ProjectRequests()
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<CustomerRequestDto>>
        GetByUserIdAsync(string userId)
    {
        return await ProjectRequests()
            .Where(x => x.CreatedByUserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<CustomerRequestDto>> GetAllAsync()
    {
        return await ProjectRequests()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> UpdateStatusAsync(
        UpdateRequestStatusDto dto)
    {
        var request = await _context.CustomerRequests
            .FirstOrDefaultAsync(x => x.Id == dto.RequestId);

        if (request == null)
            return false;

        if (!Enum.TryParse<RequestStatus>(
            dto.Status, false, out var status))
        {
            return false;
        }

        request.Status = status;
        request.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    private IQueryable<CustomerRequestDto> ProjectRequests()
    {
        return _context.CustomerRequests
            .AsNoTracking()
            .Select(x => new CustomerRequestDto
            {
                Id = x.Id,
                CustomerId = x.CustomerId,
                CustomerName = x.Customer.FullName,
                Title = x.Title,
                Description = x.Description,
                Status = x.Status.ToString(),
                CreatedByUserId = x.CreatedByUserId,
                CreatedByName = x.CreatedByUser.FullName,
                CreatedAt = x.CreatedAt,
                CommentCount = x.Comments.Count
            });
    }
}
