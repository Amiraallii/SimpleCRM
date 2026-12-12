
using SimpleCRM.Application.DTOs.Customer;

namespace SimpleCRM.Web.ViewModels.Customer;

public class CustomerListViewModel
{
    public string? SearchTerm { get; set; }

    public bool IncludeInactive { get; set; }

    public IReadOnlyList<CustomerDto> Customers { get; set; }
        = Array.Empty<CustomerDto>();
}
