
using Microsoft.EntityFrameworkCore;
using SimpleCRM.Application.DTOs.Customer;
using SimpleCRM.Application.Interfaces.Repositories;
using SimpleCRM.Infrastructure.Persistence;
using SimpleCRM.Infrastructure.Persistence.Entities;

namespace SimpleCRM.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly ApplicationDbContext _context;

    public CustomerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateAsync(CreateCustomerDto dto)
    {
        var customer = new Customer
        {
            FullName = dto.FullName.Trim(),
            PhoneNumber = dto.PhoneNumber.Trim(),
            Email = dto.Email?.Trim(),
            CompanyName = dto.CompanyName?.Trim(),
            Address = dto.Address?.Trim()
        };

        _context.Customers.Add(customer);

        await _context.SaveChangesAsync();

        return customer.Id;
    }

    public async Task<CustomerDto?> GetByIdAsync(int id)
    {
        return await _context.Customers
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new CustomerDto
            {
                Id = x.Id,
                FullName = x.FullName,
                PhoneNumber = x.PhoneNumber,
                Email = x.Email,
                CompanyName = x.CompanyName,
                Address = x.Address,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                RequestCount = x.Requests.Count
            })
            .FirstOrDefaultAsync();
    }


    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync(
        bool includeInactive = false,
        string? searchTerm = null)
    {
        var query = _context.Customers.AsNoTracking();

        if (!includeInactive)
            query = query.Where(x => x.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();

            query = query.Where(x =>
                x.FullName.Contains(term) ||
                x.PhoneNumber.Contains(term) ||
                (x.Email != null && x.Email.Contains(term)) ||
                (x.CompanyName != null && x.CompanyName.Contains(term)));
        }

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new CustomerDto
            {
                Id = x.Id,
                FullName = x.FullName,
                PhoneNumber = x.PhoneNumber,
                Email = x.Email,
                CompanyName = x.CompanyName,
                Address = x.Address,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                RequestCount = x.Requests.Count
            })
            .ToListAsync();
    }


    public async Task<bool> UpdateAsync(UpdateCustomerDto dto)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(x => x.Id == dto.Id);

        if (customer == null)
            return false;

        customer.FullName = dto.FullName.Trim();
        customer.PhoneNumber = dto.PhoneNumber.Trim();
        customer.Email = dto.Email?.Trim();
        customer.CompanyName = dto.CompanyName?.Trim();
        customer.Address = dto.Address?.Trim();
        customer.IsActive = dto.IsActive;
        customer.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> SetActiveAsync(int id, bool isActive)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(x => x.Id == id);

        if (customer == null)
            return false;

        customer.IsActive = isActive;
        customer.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}
