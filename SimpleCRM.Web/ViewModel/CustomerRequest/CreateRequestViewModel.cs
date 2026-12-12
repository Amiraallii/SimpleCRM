
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SimpleCRM.Web.ViewModels.CustomerRequest;

public class CreateRequestViewModel
{
    [Required(ErrorMessage = "Please select a customer.")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid customer.")]
    [Display(Name = "Customer")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Request title is required.")]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(2000, MinimumLength = 5)]
    public string Description { get; set; } = string.Empty;

    public IReadOnlyList<SelectListItem> Customers { get; set; }
        = Array.Empty<SelectListItem>();
}
