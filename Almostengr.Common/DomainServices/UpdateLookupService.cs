using Almostengr.Common.Domain;
using Almostengr.Common.DomainServices.Interfaces;
using Almostengr.Common.DomainServices.Resources;
using Almostengr.Common.DomainServices.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Almostengr.Common.DomainServices;

public class UpdateLookupService<TEntity, TResource> : IUpdateLookupService<TEntity, TResource>
    where TEntity : LookupEntity<TEntity>, new()
    where TResource : LookupResource
{
    private readonly DbContext _dbContext;
    private readonly DbSet<TEntity> _dbSet;
    private readonly ILogger<AddLookupService<TEntity, TResource>> _logger;
    private readonly IMapper<TEntity, TResource> _mapper;
    private readonly IQueryLookupService<TEntity, TResource> _queryService;

    public UpdateLookupService(
        DbContext dbContext,
        ILogger<AddLookupService<TEntity, TResource>> logger,
        IMapper<TEntity, TResource> mapper,
        IQueryLookupService<TEntity, TResource> queryService
    )
    {
        _dbContext = dbContext;
        _dbSet = dbContext.Set<TEntity>();
        _logger = logger;
        _mapper = mapper;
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

            var result = entity.Update(
                resource.ShortDescription,
                resource.IsActive,
                resource.ModifiedBy,
                resource.SortOrder,
                resource.FullDescription);
            if (result.Failed)
            {
                return Result<TResource>.Failure(result.Errors);
            }

            _dbSet.Update(result.Value);

            await _dbContext.SaveChangesAsync();

            resource = _mapper.ToResource(result.Value);
            return Result<TResource>.Success(resource);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return Result<TResource>.Failure(ex.Message);
        }
    }
}
