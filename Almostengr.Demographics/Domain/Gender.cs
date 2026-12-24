using Almostengr.Common.Domain;
using Almostengr.Common.DomainServices.Results;

namespace Almostengr.Demographics.Domain;

public class Gender : LookupEntity<Gender>
{
    private Gender(Guid publicId, Guid createdBy) : base(publicId, createdBy)
    {
    }

    public override Result<Gender> Create(
        Guid publicId, string shortDescription, bool isActive, Guid createdBy, int sortOrder = 1, string fullDescription = null)
    {
        Gender gender = new(publicId, createdBy);
        return gender.Update(shortDescription, isActive, createdBy, sortOrder, fullDescription);
    }
}