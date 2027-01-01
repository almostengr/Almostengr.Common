using System.ComponentModel.DataAnnotations;
using Almostengr.Common.DomainServices.Results;
using Almostengr.Common.Shared;

namespace Almostengr.Common.Domain;

public class LookupEntity<T> : Entity where T : LookupEntity<T>, new()
{
    protected LookupEntity() : base() { }

    protected LookupEntity(Guid publicId, Guid createdBy) : base(publicId, createdBy)
    {
    }

    [Required, StringLength(CommonConstants.ShortLength)]
    public string ShortDescription { get; protected set; }

    [StringLength(CommonConstants.LongLength)]
    public string FullDescription { get; protected set; }

    public bool IsActive { get; protected set; }
    public int SortOrder { get; protected set; }

    public static Result<T> Create(
        Guid publicId, string shortDescription, bool isActive, Guid createdBy, int sortOrder = 0, string fullDescription = null)
    {
        LookupEntity<T> entity = new(publicId, createdBy);
        return entity.Update(shortDescription, isActive, createdBy, sortOrder, fullDescription);
    }

    public virtual Result<T> Update(
        string shortDescription, bool isActive, Guid modifiedBy, int sortOrder, string fullDescription = null)
    {
        if (string.IsNullOrWhiteSpace(shortDescription))
        {
            return Result<T>.Failure("Short description is required.");
        }

        ShortDescription = shortDescription;
        IsActive = isActive;
        SortOrder = sortOrder;
        FullDescription = fullDescription;
        SetModified(modifiedBy);
        return Result<T>.Success((T)this);
    }
}
