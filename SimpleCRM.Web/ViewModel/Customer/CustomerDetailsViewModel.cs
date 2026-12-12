
using SimpleCRM.Application.DTOs.Customer;
using SimpleCRM.Application.DTOs.CustomerRequest;

namespace SimpleCRM.Web.ViewModels.Customer;

public class CustomerDetailsViewModel
{
    public CustomerDto Customer { get; set; } = null!;

    public IReadOnlyList<CustomerRequestDto> Requests { get; set; }
        = Array.Empty<CustomerRequestDto>();
}
