
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SimpleCRM.Application.Common;
using SimpleCRM.Application.DTOs.CustomerRequest;
using SimpleCRM.Application.DTOs.RequestComment;
using SimpleCRM.Application.Interfaces;
using SimpleCRM.Web.ViewModels.CustomerRequest;
using System.Security.Claims;

namespace SimpleCRM.Web.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Employee)]
public class CustomerRequestController : Controller
{
    private readonly ICustomerRequestService _requestService;
    private readonly ICustomerService _customerService;
    private readonly IRequestCommentService _commentService;
    private static readonly string[] AvailableStatuses =
    {
        "New",
        "InProgress",
        "WaitingForCustomer",
        "Resolved",
        "Closed"
    };

    public CustomerRequestController(
        ICustomerRequestService requestService,
        ICustomerService customerService,
        IRequestCommentService commentService)
    {
        _requestService = requestService;
        _customerService = customerService;
        _commentService = commentService;
    }

    private string? CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier);

    // GET: /CustomerRequest
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (CurrentUserId == null)
            return Challenge();

        var requests = User.IsInRole(AppRoles.Admin)
            ? await _requestService.GetAllAsync()
            : await _requestService.GetByUserIdAsync(CurrentUserId);

        var model = new RequestListViewModel
        {
            PageTitle = User.IsInRole(AppRoles.Admin)
                ? "All Customer Requests"
                : "My Registered Requests",
            Requests = requests
        };

        return View(model);
    }

    // GET: /CustomerRequest/Create?customerId=1
    [HttpGet]
    public async Task<IActionResult> Create(int? customerId)
    {
        var model = new CreateRequestViewModel
        {
            CustomerId = customerId ?? 0
        };

        await PopulateCustomersAsync(model);

        return View(model);
    }

    // POST: /CustomerRequest/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateRequestViewModel model)
    {
        if (CurrentUserId == null)
            return Challenge();

        if (!ModelState.IsValid)
        {
            await PopulateCustomersAsync(model);
            return View(model);
        }

        try
        {
            var dto = new CreateCustomerRequestDto
            {
                CustomerId = model.CustomerId,
                Title = model.Title,
                Description = model.Description
            };

            var requestId = await _requestService.CreateAsync(
                dto,
                CurrentUserId);

            TempData["Success"] =
                "Customer request registered successfully.";

            return RedirectToAction(
                nameof(Details),
                new { id = requestId });
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        await PopulateCustomersAsync(model);

        return View(model);
    }

    // GET: /CustomerRequest/Details/1

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var request = await _requestService.GetByIdAsync(id);

        if (request == null)
            return NotFound();
        if (!CanAccessRequest(request))
            return Forbid();
        var comments = await _commentService.GetByRequestIdAsync(id);

        var canManage = CanManageRequest(request);

        var model = new RequestDetailsViewModel
        {
            Request = request,
            Comments = comments,
            AvailableStatuses = AvailableStatuses,
            SelectedStatus = request.Status,
            CanChangeStatus = canManage,
            CanAddComment = true
        };

        return View(model);
    }


    // POST: /CustomerRequest/UpdateStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(
        int requestId,
        string status)
    {
        var request = await _requestService.GetByIdAsync(requestId);

        if (request == null)
            return NotFound();

        if (!CanAccessRequest(request))
            return Forbid();

        if (!AvailableStatuses.Contains(status))
        {
            TempData["Error"] = "Invalid request status.";

            return RedirectToAction(
                nameof(Details),
                new { id = requestId });
        }

        var dto = new UpdateRequestStatusDto
        {
            RequestId = requestId,
            Status = status
        };

        var updated = await _requestService.UpdateStatusAsync(dto);

        TempData[updated ? "Success" : "Error"] = updated
            ? "Request status updated successfully."
            : "Could not update request status.";

        return RedirectToAction(
            nameof(Details),
            new { id = requestId });
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(
        int requestId,
        string content)
    {
        if (CurrentUserId == null)
            return Challenge();

        var request = await _requestService.GetByIdAsync(requestId);

        if (request == null)
            return NotFound();
        if (!CanAccessRequest(request))
            return Forbid();
        if (string.IsNullOrWhiteSpace(content))
        {
            TempData["Error"] = "Comment content is required.";

            return RedirectToAction(
                nameof(Details),
                new { id = requestId });
        }

        if (content.Trim().Length > 3000)
        {
            TempData["Error"] =
                "Comment cannot exceed 3000 characters.";

            return RedirectToAction(
                nameof(Details),
                new { id = requestId });
        }

        try
        {
            var dto = new CreateRequestCommentDto
            {
                RequestId = requestId,
                Content = content
            };

            await _commentService.CreateAsync(dto, CurrentUserId);

            TempData["Success"] = "Comment added successfully.";
        }
        catch (ArgumentException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(
            nameof(Details),
            new { id = requestId });
    }


    private bool CanAccessRequest(CustomerRequestDto request)
    {
        return User.IsInRole(AppRoles.Admin) ||
               request.CreatedByUserId == CurrentUserId;
    }

    private bool CanManageRequest(CustomerRequestDto request)
    {
        return User.IsInRole(AppRoles.Admin) ||
               request.CreatedByUserId == CurrentUserId;
    }

    private async Task PopulateCustomersAsync(
        CreateRequestViewModel model)
    {
        var customers = await _customerService.GetAllAsync();

        model.Customers = customers
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = $"{x.FullName} - {x.PhoneNumber}",
                Selected = x.Id == model.CustomerId
            })
            .ToList();
    }
}
