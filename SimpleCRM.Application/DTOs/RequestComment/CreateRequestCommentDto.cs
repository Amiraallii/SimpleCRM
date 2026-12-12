
using System.ComponentModel.DataAnnotations;

namespace SimpleCRM.Application.DTOs.RequestComment;

public class CreateRequestCommentDto
{
    [Required]
    public int RequestId { get; set; }

    [Required]
    [StringLength(3000, MinimumLength = 1)]
    public string Content { get; set; } = string.Empty;
}
