using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Application.Services;

namespace TaskFlow.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CategoryService>();

        return services;
    }
}