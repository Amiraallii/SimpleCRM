
using Microsoft.Extensions.DependencyInjection;
using SimpleCRM.Application.Interfaces;
using SimpleCRM.Application.Services;

namespace SimpleCRM.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();

        services.AddScoped<ICustomerRequestService,
            CustomerRequestService>();

        services.AddScoped<IRequestCommentService,
            RequestCommentService>();
        return services;
    }
}
