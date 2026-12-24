using Almostengr.ApiKeys.DomainServices.Resources;
using Almostengr.Common.DomainServices.Interfaces;

namespace Almostengr.ApiKeys.DomainServices.Interfaces;

public interface IUpsertApiKeyService : ICommandService<ApiKeyResource>;
