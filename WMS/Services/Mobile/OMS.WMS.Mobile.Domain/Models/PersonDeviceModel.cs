
namespace OMS.WMS.Mobile.Domain.Models;

public class PersonDeviceModel
{
    public Guid PersonId { get; set; }
    public Guid DeviceId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid? ids_usr_sub { get; set; }
    public string push_token { get; set; } = string.Empty;
}
