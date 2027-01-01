using System.Security.Cryptography;
using Almostengr.ApiKeys.Domain;
using Almostengr.ApiKeys.DomainServices.Interfaces;
using Almostengr.ApiKeys.DomainServices.Resources;
using Almostengr.Common.DomainServices.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Almostengr.ApiKeys.DomainServices;

public sealed class UpsertApiKeyService : ApiKeyService, IUpsertApiKeyService
{
    private readonly DbContext _dbContext;
    private readonly DbSet<ApiKey> _dbSet;
    private readonly ILogger<UpsertApiKeyService> _logger;
    private readonly IQueryApiKeyService _queryService;

    public UpsertApiKeyService(
        DbContext dbContext,
        IQueryApiKeyService queryService,
        ILogger<UpsertApiKeyService> logger)
    {
        _dbContext = dbContext;
        _dbSet = dbContext.Set<ApiKey>();
        _logger = logger;
        _queryService = queryService;
    }

    public async Task<Result<ApiKeyResource>> ExecuteAsync(ApiKeyResource resource, bool commitTransaction = true)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(resource, nameof(resource));

            var entity = await _dbSet.SingleOrDefaultAsync(r => r.ApplicationUserId == resource.UserId);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                _logger.LogInformation("Removed API key for user {UserId}", resource.UserId);
            }

            var newResource = GenerateApiKey();

            while (await _queryService.ExistsAsync(newResource.PlainTextKey))
            {
                newResource = GenerateApiKey();
            }

            var result = ApiKey.Create(resource.UserId, newResource.HashedKey, resource.ModifiedBy);
            if (result.Failed)
            {
                return Result<ApiKeyResource>.Failure(result.Errors);
            }

            await _dbSet.AddAsync(result.Value);
            _logger.LogInformation("Created API key for user {UserId}", resource.UserId);

            if (commitTransaction)
            {
                await _dbContext.SaveChangesAsync();
                _logger.LogInformation("API keys committed succesfully.");
            }

            resource.PlainTextKey = newResource.PlainTextKey;
            return Result<ApiKeyResource>.Success(resource);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return Result<ApiKeyResource>.Failure(ex.Message);
        }
    }

    private static ApiKeyResource GenerateApiKey()
    {
        byte[] randomBytes = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }

        string base64Key = Convert.ToBase64String(randomBytes)
            .Replace("/", "_")
            .Replace("+", "-")
            .Replace("=", "");

        string plainTextKey = base64Key;
        string hashedKey = ToApiKeyHash(plainTextKey);
        string keyPrefix = plainTextKey.Substring(0, 9); // e.g., "city_ABCD"

        return new ApiKeyResource
        {
            PlainTextKey = plainTextKey,
            HashedKey = hashedKey,
            Prefix = keyPrefix
        };
    }
}