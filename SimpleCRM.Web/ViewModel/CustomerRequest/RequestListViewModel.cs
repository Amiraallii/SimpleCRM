
using SimpleCRM.Application.DTOs.CustomerRequest;

namespace SimpleCRM.Web.ViewModels.CustomerRequest;

public class RequestListViewModel
{
    public IReadOnlyList<CustomerRequestDto> Requests { get; set; }
        = Array.Empty<CustomerRequestDto>();

    public string? PageTitle { get; set; }
}
