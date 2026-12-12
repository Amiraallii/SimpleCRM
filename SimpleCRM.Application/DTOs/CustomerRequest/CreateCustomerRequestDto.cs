
using System.ComponentModel.DataAnnotations;

namespace SimpleCRM.Application.DTOs.CustomerRequest;

public class CreateCustomerRequestDto
{
    [Required]
    public int CustomerId { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000, MinimumLength = 5)]
    public string Description { get; set; } = string.Empty;
}
