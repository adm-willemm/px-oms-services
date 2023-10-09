using BuildingBlocks.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Warehouse.Data.Models.Requests.Devices;

public class CreateDeviceRequest
{
    [Required]
    public DeviceTypeEnum DeviceTypeId { get; set; }

    [Required]
    public string SerialNo { get; set; }

    [Required]
    public string Make { get; set; }

    [Required]
    public string Model { get; set; }

    [Required]
    public string IMEI_1 { get; set; }

    [Required]
    public string IMEI_2 { get; set; }

    [Required]
    public string PlatformVersion { get; set; }
}
