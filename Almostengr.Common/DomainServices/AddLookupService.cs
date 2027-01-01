using Almostengr.Common.Domain;
using Almostengr.Common.DomainServices.Interfaces;
using Almostengr.Common.DomainServices.Resources;
using Almostengr.Common.DomainServices.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Almostengr.Common.DomainServices;

public class AddLookupService<TEntity, TResource> : IAddLookupService<TEntity, TResource>
    where TEntity : LookupEntity<TEntity>, new()
    where TResource : LookupResource
{
    private readonly DbContext _dbContext;
    private readonly DbSet<TEntity> _dbSet;
    private readonly ILogger<AddLookupService<TEntity, TResource>> _logger;
    private readonly IMapper<TEntity, TResource> _mapper;

    public AddLookupService(DbContext dbContext,
        ILogger<AddLookupService<TEntity, TResource>> logger,
        IMapper<TEntity, TResource> mapper
    )
    {
        _dbContext = dbContext;
        _dbSet = dbContext.Set<TEntity>();
        _logger = logger;
        _mapper = mapper;
    }

    public virtual async Task<Result<TResource>> ExecuteAsync(TResource resource)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(resource, nameof(resource));

            var result = LookupEntity<TEntity>.Create(
                resource.PublicId,
                resource.ShortDescription,
                resource.IsActive,
                resource.CreatedBy,
                resource.SortOrder,
                resource.FullDescription);
            if (result.Failed)
            {
                return Result<TResource>.Failure(result.Errors);
            }

            await _dbSet.AddAsync(result.Value);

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
