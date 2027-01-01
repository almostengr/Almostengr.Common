using Almostengr.Common.Domain;
using Almostengr.Common.DomainServices.Resources;

namespace Almostengr.Common.DomainServices.Interfaces;

public interface IDeleteLookupService<TEntity, TResource>
    where TEntity : LookupEntity<TEntity>, new()
    where TResource : LookupResource
{
}