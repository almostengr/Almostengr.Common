using System.ComponentModel.DataAnnotations;

namespace Almostengr.Common.Common.Domain;

public abstract class Entity
{
    protected Entity() { }

    protected Entity(Guid publicId, Guid createdBy) : base()
    {
        if (createdBy == Guid.Empty)
        {
            throw new ArgumentNullException(nameof(createdBy), "Created by is required.");
        }

        PublicId = publicId == Guid.Empty ? Guid.NewGuid() : publicId;
        CreatedBy = createdBy;
        CreatedDate = DateTimeOffset.UtcNow;
        SetModified(createdBy);
    }

    [Key]
    public int Id { get; protected set; }

    public Guid PublicId { get; protected set; }
    public Guid CreatedBy { get; protected set; }
    public DateTimeOffset CreatedDate { get; protected set; }
    public Guid ModifiedBy { get; protected set; }
    public DateTimeOffset ModifiedDate { get; protected set; }

    protected void SetModified(Guid modifiedBy)
    {
        if (modifiedBy == Guid.Empty)
        {
            throw new ArgumentNullException(nameof(modifiedBy), "Modified by is required.");
        }

        ModifiedDate = DateTimeOffset.UtcNow;
        ModifiedBy = modifiedBy;
    }
}
