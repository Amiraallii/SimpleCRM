
using Microsoft.EntityFrameworkCore;
using SimpleCRM.Application.DTOs.RequestComment;
using SimpleCRM.Application.Interfaces.Repositories;
using SimpleCRM.Infrastructure.Persistence;
using SimpleCRM.Infrastructure.Persistence.Entities;

namespace SimpleCRM.Infrastructure.Repositories;

public class RequestCommentRepository : IRequestCommentRepository
{
    private readonly ApplicationDbContext _context;

    public RequestCommentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateAsync(
        CreateRequestCommentDto dto,
        string userId)
    {
        var requestExists = await _context.CustomerRequests
            .AnyAsync(x => x.Id == dto.RequestId);

        if (!requestExists)
            throw new InvalidOperationException(
                "Customer request does not exist.");

        var userExists = await _context.Users
            .AnyAsync(x => x.Id == userId && x.IsActive);

        if (!userExists)
            throw new InvalidOperationException(
                "User does not exist or is inactive.");

        var comment = new RequestComment
        {
            RequestId = dto.RequestId,
            UserId = userId,
            Content = dto.Content.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.RequestComments.Add(comment);

        await _context.SaveChangesAsync();

        return comment.Id;
    }

    public async Task<IReadOnlyList<RequestCommentDto>>
        GetByRequestIdAsync(int requestId)
    {
        return await _context.RequestComments
            .AsNoTracking()
            .Where(x => x.RequestId == requestId)
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .Select(x => new RequestCommentDto
            {
                Id = x.Id,
                RequestId = x.RequestId,
                UserId = x.UserId,
                UserFullName = x.User.FullName,
                Content = x.Content,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();
    }
}
