
namespace OMS.WMS.Mobile.Domain.Models;

public class CompleteLinkRequest
{
    public BuildingBlocks.Domain.Models.PersonDeviceDto Mapping { get; set; } = null!;
    public BuildingBlocks.Domain.Models.DeviceDto Model { get; set; } = null!;
}
