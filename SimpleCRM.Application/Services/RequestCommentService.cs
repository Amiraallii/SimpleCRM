
using SimpleCRM.Application.DTOs.RequestComment;
using SimpleCRM.Application.Interfaces;
using SimpleCRM.Application.Interfaces.Repositories;

namespace SimpleCRM.Application.Services;

public class RequestCommentService : IRequestCommentService
{
    private readonly IRequestCommentRepository _commentRepository;

    public RequestCommentService(
        IRequestCommentRepository commentRepository)
    {
        _commentRepository = commentRepository;
    }

    public async Task<int> CreateAsync(
        CreateRequestCommentDto dto,
        string userId)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (dto.RequestId <= 0)
            throw new ArgumentException("Invalid request ID.");

        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID is required.");

        if (string.IsNullOrWhiteSpace(dto.Content))
            throw new ArgumentException("Comment content is required.");

        if (dto.Content.Trim().Length > 3000)
            throw new ArgumentException(
                "Comment cannot exceed 3000 characters.");

        return await _commentRepository.CreateAsync(dto, userId);
    }

    public Task<IReadOnlyList<RequestCommentDto>> GetByRequestIdAsync(
        int requestId)
    {
        if (requestId <= 0)
            throw new ArgumentException("Invalid request ID.");

        return _commentRepository.GetByRequestIdAsync(requestId);
    }
}
