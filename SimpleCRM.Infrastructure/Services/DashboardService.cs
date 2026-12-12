using Microsoft.EntityFrameworkCore;
using SimpleCRM.Application.Common;
using SimpleCRM.Application.DTOs.Dashboard;
using SimpleCRM.Application.Interfaces;
using SimpleCRM.Infrastructure.Persistence;
using SimpleCRM.Infrastructure.Persistence.Entities;

namespace SimpleCRM.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;

    public DashboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetAdminSummaryAsync()
    {
        var requests = _context.CustomerRequests.AsNoTracking();

        return new DashboardSummaryDto
        {
            TotalCustomers = await _context.Customers.CountAsync(),
            ActiveCustomers = await _context.Customers.CountAsync(c => c.IsActive),

            TotalRequests = await requests.CountAsync(),
            NewRequests = await requests.CountAsync(r => r.Status == RequestStatus.New),
            InProgressRequests = await requests.CountAsync(r => r.Status == RequestStatus.InProgress),
            WaitingForCustomerRequests = await requests.CountAsync(r => r.Status == RequestStatus.WaitingForCustomer),
            ResolvedRequests = await requests.CountAsync(r => r.Status == RequestStatus.Resolved),
            ClosedRequests = await requests.CountAsync(r => r.Status == RequestStatus.Closed),

            RecentRequests = await requests
                .OrderByDescending(r => r.CreatedAt)
                .Take(5)
                .Select(r => new RecentRequestDto
                {
                    Id = r.Id,
                    CustomerName = r.Customer.FullName,
                    Title = r.Title,
                    Status = r.Status.ToString(),
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync()
        };
    }

    public async Task<DashboardSummaryDto> GetEmployeeSummaryAsync(string userId)
    {
        var requests = _context.CustomerRequests
            .AsNoTracking()
            .Where(r => r.CreatedByUserId == userId);

        return new DashboardSummaryDto
        {
            MyRequests = await requests.CountAsync(),

            NewRequests = await requests.CountAsync(r => r.Status == RequestStatus.New),
            InProgressRequests = await requests.CountAsync(r => r.Status == RequestStatus.InProgress),
            WaitingForCustomerRequests = await requests.CountAsync(r => r.Status == RequestStatus.WaitingForCustomer),
            ResolvedRequests = await requests.CountAsync(r => r.Status == RequestStatus.Resolved),
            ClosedRequests = await requests.CountAsync(r => r.Status == RequestStatus.Closed),

            RecentRequests = await requests
                .OrderByDescending(r => r.CreatedAt)
                .Take(5)
                .Select(r => new RecentRequestDto
                {
                    Id = r.Id,
                    CustomerName = r.Customer.FullName,
                    Title = r.Title,
                    Status = r.Status.ToString(),
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync()
        };
    }
}