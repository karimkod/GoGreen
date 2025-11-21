using Microsoft.Extensions.DependencyInjection;

namespace GoGreen.Trees;

public static class DependencyInjection
{
    public static IServiceCollection AddTrees(this IServiceCollection services)
    {
        return services;
    }
    
}