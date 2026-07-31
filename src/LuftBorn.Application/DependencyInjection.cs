using LuftBorn.Application.Products.Abstractions;
using LuftBorn.Application.Products.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LuftBorn.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
