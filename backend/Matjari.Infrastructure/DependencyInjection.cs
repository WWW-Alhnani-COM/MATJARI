using Matjari.Application.Tenancy;
using Matjari.Infrastructure.Commerce;
using Matjari.Infrastructure.Persistence;
using Matjari.Infrastructure.Security;
using Matjari.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
namespace Matjari.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddMatjariInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(provider => provider.GetRequiredService<TenantContext>());
        services.AddScoped<ITenantContextAccessor>(provider => provider.GetRequiredService<TenantContext>());
        services.AddScoped<IStoreHostResolver, StoreHostResolver>();
        services.AddDbContext<MatjariDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<TenantTransactionExecutor>();
        services.AddScoped<StoreAccessExecutor>();
        services.AddScoped<StoreCreationExecutor>();
        services.AddScoped<StoreOnboardingExecutor>();
        services.AddScoped<StorePublishReadinessExecutor>();
        services.AddScoped<PublicStorefrontExecutor>();
        services.AddScoped<StoreProductExecutor>();
        services.AddScoped<StoreSetupExecutor>();
        services.AddScoped<StoreActivityExecutor>();
        services.AddScoped<StoreIdentityExecutor>();
        services.AddScoped<StoreDesignExecutor>();
        services.AddScoped<OrderLifecycleExecutor>();
        services.AddSingleton<PasswordHashService>();
        return services;
    }
}
