using Almostengr.Common.DomainServices.Results;

namespace Almostengr.Common.Common.DomainServices.Results;

public sealed class NotFoundResult<TValue> : Result<TValue>
{
    public NotFoundResult() : base(default, ["Not found."])
    {
    }
}