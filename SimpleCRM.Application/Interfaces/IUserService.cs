
using SimpleCRM.Application.DTOs.User;

namespace SimpleCRM.Application.Interfaces;

public interface IUserService
{
    Task<string> CreateAsync(CreateUserDto dto);

    Task<IReadOnlyList<UserDto>> GetAllAsync();

    Task<bool> SetActiveAsync(
        string userId,
        bool isActive,
        string performedByUserId);
}
