using HTMS.Application.Repository;
using HTMS.Domain.Entities;
using HTMS.Domain.Models;
using Microsoft.Extensions.DependencyInjection;

namespace HTMS.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IRepository<Node>, NodeRepository>()
                .AddDbContext<ApplicationDbContext>();
        
        return services;
    }
}