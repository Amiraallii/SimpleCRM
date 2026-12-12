
using System.ComponentModel.DataAnnotations;
using SimpleCRM.Application.DTOs.CustomerRequest;
using SimpleCRM.Application.DTOs.RequestComment;

namespace SimpleCRM.Web.ViewModels.CustomerRequest;

public class RequestDetailsViewModel
{
    public CustomerRequestDto Request { get; set; } = null!;

    public IReadOnlyList<string> AvailableStatuses { get; set; }
        = Array.Empty<string>();

    public IReadOnlyList<RequestCommentDto> Comments { get; set; }
        = Array.Empty<RequestCommentDto>();

    [Required]
    public string SelectedStatus { get; set; } = string.Empty;

    [StringLength(3000, MinimumLength = 1)]
    [Display(Name = "New Comment")]
    public string CommentContent { get; set; } = string.Empty;

    public bool CanChangeStatus { get; set; }

    public bool CanAddComment { get; set; }
}
