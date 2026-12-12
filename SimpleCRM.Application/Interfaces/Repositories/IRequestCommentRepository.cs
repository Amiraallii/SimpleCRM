
using SimpleCRM.Application.DTOs.RequestComment;

namespace SimpleCRM.Application.Interfaces.Repositories;

public interface IRequestCommentRepository
{
    Task<int> CreateAsync(
        CreateRequestCommentDto dto,
        string userId);

    Task<IReadOnlyList<RequestCommentDto>> GetByRequestIdAsync(
        int requestId);
}
