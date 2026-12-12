
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SimpleCRM.Application.Common;
using SimpleCRM.Application.DTOs.User;
using SimpleCRM.Application.Interfaces;
using SimpleCRM.Infrastructure.Persistence.Entities;

namespace SimpleCRM.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<string> CreateAsync(CreateUserDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (string.IsNullOrWhiteSpace(dto.FullName))
            throw new ArgumentException("Full name is required.");

        if (string.IsNullOrWhiteSpace(dto.UserName))
            throw new ArgumentException("Username is required.");

        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new ArgumentException("Email is required.");

        if (string.IsNullOrWhiteSpace(dto.Password))
            throw new ArgumentException("Password is required.");

        if (dto.Role != AppRoles.Admin &&
            dto.Role != AppRoles.Employee)
        {
            throw new ArgumentException("Invalid user role.");
        }

        if (!await _roleManager.RoleExistsAsync(dto.Role))
            throw new InvalidOperationException(
                $"Role '{dto.Role}' does not exist.");

        var user = new ApplicationUser
        {
            FullName = dto.FullName.Trim(),
            UserName = dto.UserName.Trim(),
            Email = dto.Email.Trim(),
            IsActive = true,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(
            user,
            dto.Password);

        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ",
                    createResult.Errors.Select(x => x.Description)));
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            dto.Role);

        if (!roleResult.Succeeded)
        {
            // Roll back user creation if role assignment fails.
            await _userManager.DeleteAsync(user);

            throw new InvalidOperationException(
                string.Join("; ",
                    roleResult.Errors.Select(x => x.Description)));
        }

        return user.Id;
    }

    public async Task<IReadOnlyList<UserDto>> GetAllAsync()
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        var result = new List<UserDto>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            result.Add(new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                IsActive = user.IsActive,
                Role = roles.FirstOrDefault() ?? string.Empty,
                CreatedAt = user.CreatedAt
            });
        }

        return result;
    }

    public async Task<bool> SetActiveAsync(
        string userId,
        bool isActive,
        string performedByUserId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID is required.");

        if (string.IsNullOrWhiteSpace(performedByUserId))
            throw new ArgumentException("Performing user ID is required.");

        if (userId == performedByUserId)
            throw new InvalidOperationException(
                "You cannot deactivate or change your own account status.");

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return false;

        if (user.IsActive == isActive)
            return true;

        user.IsActive = isActive;

        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ",
                    updateResult.Errors.Select(x => x.Description)));
        }

        // Invalidate existing authentication sessions.
        var securityStampResult =
            await _userManager.UpdateSecurityStampAsync(user);

        if (!securityStampResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Could not invalidate existing authentication sessions.");
        }

        return true;
    }
}
