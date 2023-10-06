using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Warehouse.Data.Models.Requests.CourierDrivers;

public class UpdateCourierDriverStatusRequest
{
    [Required]
    public Guid CourierId { get; set; }

    [Required]
    public Guid PersonId { get; set; }

    public bool IsActive { get; set; } = true;
}