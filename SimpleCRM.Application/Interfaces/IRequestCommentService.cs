
using SimpleCRM.Application.DTOs.RequestComment;

namespace SimpleCRM.Application.Interfaces;

public interface IRequestCommentService
{
    Task<int> CreateAsync(
        CreateRequestCommentDto dto,
        string userId);

    Task<IReadOnlyList<RequestCommentDto>> GetByRequestIdAsync(
        int requestId);
}
