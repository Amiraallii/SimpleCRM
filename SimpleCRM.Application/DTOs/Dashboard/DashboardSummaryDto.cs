namespace SimpleCRM.Application.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public int TotalCustomers { get; set; }
    public int ActiveCustomers { get; set; }

    public int TotalRequests { get; set; }
    public int NewRequests { get; set; }
    public int InProgressRequests { get; set; }
    public int WaitingForCustomerRequests { get; set; }
    public int ResolvedRequests { get; set; }
    public int ClosedRequests { get; set; }

    public int MyRequests { get; set; }

    public List<RecentRequestDto> RecentRequests { get; set; } = new();
}

public class RecentRequestDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}