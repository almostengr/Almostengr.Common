using Almostengr.Common.DomainServices.Resources;

namespace Almostengr.ApiKeys.DomainServices.Resources;

public sealed class ApiKeyResource : Resource
{
    public string PlainTextKey { get; set; }
    public string HashedKey { get; set; }
    public string Prefix { get; set; }
    public Guid UserId { get; set; }
}