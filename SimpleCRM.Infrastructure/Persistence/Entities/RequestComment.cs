
namespace SimpleCRM.Infrastructure.Persistence.Entities;

public class RequestComment
{
    public int Id { get; set; }

    public int RequestId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    // Navigation Properties
    public CustomerRequest Request { get; set; } = null!;

    public ApplicationUser User { get; set; } = null!;
}
