using Almostengr.Common.Domain;
using Almostengr.Common.DomainServices.Interfaces;
using Almostengr.Common.DomainServices.Resources;
using Microsoft.EntityFrameworkCore;

namespace Almostengr.Common.DomainServices;

public class QueryLookupService<TEntity, TResource> : QueryService<TEntity, TResource>, IQueryLookupService<TEntity, TResource>
    where TEntity : LookupEntity<TEntity>, new()
    where TResource : LookupResource
{
    public QueryLookupService(
        DbContext dbContext, IMapper<TEntity, TResource> mapper) : base(dbContext, mapper)
    {
    }

    public virtual async Task<IEnumerable<LookupResource>> GetListAsync(bool sortDescending = false, bool activeOnly = true)
    {
        IQueryable<TEntity> query = _dbSet.AsQueryable();

        if (activeOnly)
        {
            query = query.Where(t => t.IsActive);
        }

        query = sortDescending ? query.OrderByDescending(t => t.ShortDescription) : query.OrderBy(t => t.ShortDescription);

        var resources = await query
            .Select(i => _mapper.ToResource(i))
            .ToListAsync();
        return resources;
    }
}
