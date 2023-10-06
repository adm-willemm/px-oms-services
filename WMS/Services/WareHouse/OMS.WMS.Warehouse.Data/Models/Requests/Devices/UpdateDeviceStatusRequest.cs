using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Warehouse.Data.Models.Requests.Devices;

public class UpdateDeviceStatusRequest
{
    [Required]
    public bool IsActive { get; set; } = false;
    public Guid DeviceId { get; set; }
}