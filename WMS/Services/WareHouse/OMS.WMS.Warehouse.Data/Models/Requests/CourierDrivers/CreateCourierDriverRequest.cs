using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Warehouse.Data.Models.Requests.CourierDrivers;

public class CreateCourierDriverRequest
{
    [Required]
    public Guid CourierId { get; set; }

    [Required]
    public Guid PersonId { get; set; }

    [Required]
    public string IdCardScan { get; set; }

    [Required]
    public string VehicleLicenseScan { get; set; }

    [Required]
    public string CellNumber { get; set; }

    [Required]
    public bool HasFlags { get; set; }
}