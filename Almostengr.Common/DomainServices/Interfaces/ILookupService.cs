using Almostengr.Common.DomainServices.Resources;
using Almostengr.Common.Domain;

namespace Almostengr.Common.DomainServices.Interfaces;

public interface ILookupService<TEntity, TResource> where TEntity : LookupEntity<TEntity> where TResource : LookupResource
{
    Task<IEnumerable<LookupResource>> GetListAsync(bool sortDescending = false, bool activeOnly = true);
}
