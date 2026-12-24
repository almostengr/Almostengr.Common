using Almostengr.ApiKeys.DomainServices;
using Almostengr.ApiKeys.DomainServices.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Almostengr.ApiKeys.Shared;

public static class ApiKeyExtensions
{
    public static void AddApiKeyServices(this IServiceCollection services)
    {
        services.AddTransient<IQueryApiKeyService, QueryApiKeyService>();
        services.AddTransient<IUpsertApiKeyService, UpsertApiKeyService>();
    }
}