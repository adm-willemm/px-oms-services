
namespace OMS.WMS.Mobile.Domain.Models;

public class CompleteLinkRequest
{
    public PersonDeviceModel Mapping { get; set; } = null!;
    public BuildingBlocks.Domain.Models.DeviceDto Model { get; set; } = null!;

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid ModifiedBy { get; set; }

    public DateTimeOffset Modified { get; set; }
}
