
using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Address.Data.Filters;

public class GetAddressFilter
{
    public Guid? PersonId { get; set; } = Guid.Empty;
    public Guid? CompanyId { get;set; } = Guid.Empty;
    public Guid? RegionId { get; set; } = Guid.Empty;
    public int? AddressTypeId { get; set; } = 0;
    public int? ProvinceId { get;set; } = 0;
    public bool? IsActive { get; set; } = null;          

    public bool MustApplyFilter()
    {
        return
            this.PersonId.HasValue && (this.PersonId.Value != Guid.Empty) ||
            this.IsActive.HasValue ||
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
            this.RegionId.HasValue && (this.RegionId.Value != Guid.Empty) ||
            this.ProvinceId >= 0 ||
            this.AddressTypeId >= 0;
    }
}
