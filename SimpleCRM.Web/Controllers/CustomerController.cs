
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleCRM.Application.Common;
using SimpleCRM.Application.DTOs.Customer;
using SimpleCRM.Application.Interfaces;
using SimpleCRM.Web.ViewModels.Customer;

namespace SimpleCRM.Web.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Employee)]
public class CustomerController : Controller
{
    private readonly ICustomerService _customerService;
    private readonly ICustomerRequestService _requestService;
    public CustomerController(ICustomerService customerService, ICustomerRequestService requestService)
    {
        _customerService = customerService;
        _requestService = requestService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? searchTerm,
        bool includeInactive = false)
    {
        var customers = await _customerService.GetAllAsync(
            includeInactive,
            searchTerm);

        var model = new CustomerListViewModel
        {
            SearchTerm = searchTerm,
            IncludeInactive = includeInactive,
            Customers = customers
        };

        return View(model);
    }


    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var customer = await _customerService.GetByIdAsync(id);

        if (customer == null)
            return NotFound();

        var requests = await _requestService.GetByCustomerIdAsync(id);

        var model = new CustomerDetailsViewModel
        {
            Customer = customer,
            Requests = requests
        };

        return View(model);
    }


    [HttpGet]
    public IActionResult Create()
    {
        return View(new CustomerFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CustomerFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var dto = new CreateCustomerDto
            {
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                CompanyName = model.CompanyName,
                Address = model.Address
            };

            await _customerService.CreateAsync(dto);

            TempData["Success"] =
                "Customer registered successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var customer = await _customerService.GetByIdAsync(id);

        if (customer == null)
            return NotFound();

        var model = new CustomerFormViewModel
        {
            Id = customer.Id,
            FullName = customer.FullName,
            PhoneNumber = customer.PhoneNumber,
            Email = customer.Email,
            CompanyName = customer.CompanyName,
            Address = customer.Address,
            IsActive = customer.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        CustomerFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var dto = new UpdateCustomerDto
            {
                Id = model.Id,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                CompanyName = model.CompanyName,
                Address = model.Address,
                IsActive = model.IsActive
            };

            var updated = await _customerService.UpdateAsync(dto);

            if (!updated)
                return NotFound();

            TempData["Success"] =
                "Customer updated successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        return View(model);
    }

    // POST: /Customer/SetActive
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(
        int id,
        bool isActive)
    {
        var updated = await _customerService.SetActiveAsync(
            id,
            isActive);

        if (!updated)
        {
            TempData["Error"] = "Customer not found.";
        }
        else
        {
            TempData["Success"] = isActive
                ? "Customer activated successfully."
                : "Customer deactivated successfully.";
        }

        return RedirectToAction(nameof(Index));
    }
}
