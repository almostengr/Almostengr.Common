namespace Almostengr.ApiKeys.DomainServices.Interfaces;

public interface IQueryApiKeyService
{
    Task<bool> Exists(string apiKey);
    Task<Guid> GetUserIdAsync(string apiKey);
}