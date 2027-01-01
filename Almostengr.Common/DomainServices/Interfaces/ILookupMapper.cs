using Almostengr.Common.DomainServices.Resources;
using Almostengr.Common.Domain;

namespace Almostengr.Common.DomainServices.Interfaces;

public interface ILookupMapper<TEntity, TResource> : IMapper<TEntity, TResource>
    where TEntity : LookupEntity<TEntity>, new()
    where TResource : LookupResource
{
    KeyValuePair<int, string> ToKeyValuePair(TEntity entity);
}
