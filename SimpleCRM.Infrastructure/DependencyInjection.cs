
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SimpleCRM.Application.Interfaces;
using SimpleCRM.Application.Interfaces.Repositories;
using SimpleCRM.Infrastructure.Persistence;
using SimpleCRM.Infrastructure.Persistence.Entities;
using SimpleCRM.Infrastructure.Repositories;
using SimpleCRM.Infrastructure.Services;
using System.Security.Claims;


namespace SimpleCRM.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "DefaultConnection was not configured.");
        services.AddScoped<IUserService, UserService>();

        // Database
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        // ASP.NET Core Identity
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            // User settings
            options.User.RequireUniqueEmail = true;

            // Password settings
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = true;

            // Lockout settings
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan =
                TimeSpan.FromMinutes(15);

            // Sign-in settings
            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // Authentication Cookie
        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = "SimpleCRM.Auth";
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;

            options.LoginPath = "/Account/Login";
            options.LogoutPath = "/Account/Logout";
            options.AccessDeniedPath = "/Account/AccessDenied";

            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.SlidingExpiration = true;

            options.Cookie.SameSite = SameSiteMode.Lax;

            options.Cookie.SecurePolicy =
                CookieSecurePolicy.Always;

            options.Events.OnValidatePrincipal = async context =>
            {
                var userId = context.Principal?.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(userId))
                {
                    context.RejectPrincipal();

                    await context.HttpContext.SignOutAsync(
                        IdentityConstants.ApplicationScheme);

                    return;
                }

                var userManager = context.HttpContext.RequestServices
                    .GetRequiredService<UserManager<ApplicationUser>>();

                var user = await userManager.FindByIdAsync(userId);

                if (user == null || !user.IsActive)
                {
                    context.RejectPrincipal();

                    await context.HttpContext.SignOutAsync(
                        IdentityConstants.ApplicationScheme);
                }
            };

        });

        // Repositories
        services.AddScoped<ICustomerRepository, CustomerRepository>();

        services.AddScoped<ICustomerRequestRepository,
            CustomerRequestRepository>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IRequestCommentRepository,
            RequestCommentRepository>();

        return services;
    }
}
