using SimpleCRM.Application.DTOs.Dashboard;

namespace SimpleCRM.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetAdminSummaryAsync();
    Task<DashboardSummaryDto> GetEmployeeSummaryAsync(string userId);
}