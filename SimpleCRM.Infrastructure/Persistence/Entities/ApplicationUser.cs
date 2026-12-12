
using Microsoft.AspNetCore.Identity;

namespace SimpleCRM.Infrastructure.Persistence.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    // Navigation Properties
    public ICollection<CustomerRequest> CreatedRequests { get; set; }
        = new List<CustomerRequest>();

    public ICollection<RequestComment> Comments { get; set; }
        = new List<RequestComment>();
}
