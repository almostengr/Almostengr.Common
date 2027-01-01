namespace Almostengr.ApiKeys.DomainServices.Interfaces;

public interface IQueryApiKeyService
{
    Task<bool> ExistsAsync(string apiKey);
    Task<Guid> GetUserIdAsync(string apiKey);
}