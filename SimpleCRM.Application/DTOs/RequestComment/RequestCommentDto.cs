
namespace SimpleCRM.Application.DTOs.RequestComment;

public class RequestCommentDto
{
    public int Id { get; set; }

    public int RequestId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string UserFullName { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
