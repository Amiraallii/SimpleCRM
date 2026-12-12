using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleCRM.Application.Common;
using SimpleCRM.Application.Interfaces;
using SimpleCRM.Web.ViewModels;
using System.Security.Claims;

namespace SimpleCRM.Web.Controllers;

[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Employee}")]
public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        var isAdmin = User.IsInRole(AppRoles.Admin);

        var summary = isAdmin
            ? await _dashboardService.GetAdminSummaryAsync()
            : await _dashboardService.GetEmployeeSummaryAsync(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

        return View(new DashboardViewModel
        {
            Summary = summary,
            IsAdmin = isAdmin
        });
    }
}