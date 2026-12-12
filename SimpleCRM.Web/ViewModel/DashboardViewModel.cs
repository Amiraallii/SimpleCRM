using SimpleCRM.Application.DTOs.Dashboard;

namespace SimpleCRM.Web.ViewModels;

public class DashboardViewModel
{
    public DashboardSummaryDto Summary { get; set; } = new();
    public bool IsAdmin { get; set; }
}