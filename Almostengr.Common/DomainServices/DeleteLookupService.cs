using Almostengr.Common.Domain;
using Almostengr.Common.DomainServices.Interfaces;
using Almostengr.Common.DomainServices.Resources;
using Almostengr.Common.DomainServices.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Almostengr.Common.DomainServices;

public class DeleteLookupService<TEntity, TResource> : IDeleteLookupService<TEntity, TResource>
    where TEntity : LookupEntity<TEntity>, new()
    where TResource : LookupResource
{
    private readonly DbContext _dbContext;
    private readonly DbSet<TEntity> _dbSet;
    private readonly ILogger<DeleteLookupService<TEntity, TResource>> _logger;
    private readonly IQueryLookupService<TEntity, TResource> _queryService;

    public DeleteLookupService(
        DbContext dbContext,
        ILogger<DeleteLookupService<TEntity, TResource>> logger,
        IQueryLookupService<TEntity, TResource> queryService
    )
    {
        _dbContext = dbContext;
        _dbSet = dbContext.Set<TEntity>();
        _logger = logger;
        _queryService = queryService;
    }

    public virtual async Task<Result<TResource>> ExecuteAsync(TResource resource)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(resource, nameof(resource));

            var entity = await _queryService.GetEntityByPublicIdAsync(resource.PublicId);
            if (entity == null)
            {
                return Result<TResource>.Failure("Not found.");
            }

            _dbSet.Remove(entity);

            await _dbContext.SaveChangesAsync();

            return Result<TResource>.Success(null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return Result<TResource>.Failure(ex.Message);
        }
    }
}
