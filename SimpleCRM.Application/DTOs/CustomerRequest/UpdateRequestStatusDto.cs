
using System.ComponentModel.DataAnnotations;

namespace SimpleCRM.Application.DTOs.CustomerRequest;

public class UpdateRequestStatusDto
{
    public int RequestId { get; set; }

    [Required]
    [RegularExpression("New|InProgress|WaitingForCustomer|Resolved|Closed")]
    public string Status { get; set; } = string.Empty;
}
