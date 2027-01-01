using Almostengr.Common.DomainServices.Resources;
using Almostengr.Common.Domain;

namespace Almostengr.Common.DomainServices.Interfaces;

public interface IMapper<TEntity, TResource>
    where TEntity : Entity
    where TResource : Resource
{
    TResource ToResource(TEntity entity);
}
