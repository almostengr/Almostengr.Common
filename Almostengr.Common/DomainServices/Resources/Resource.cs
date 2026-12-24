namespace Almostengr.Common.Common.DomainServices.Resources;

public abstract class Resource
{
    public Guid PublicId { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public Guid ModifiedBy { get; set; }
    public DateTimeOffset ModifiedDate { get; set; }
}
