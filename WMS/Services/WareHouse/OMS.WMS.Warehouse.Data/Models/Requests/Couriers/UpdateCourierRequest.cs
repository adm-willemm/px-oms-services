using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Warehouse.Data.Models.Requests.Couriers;

public class UpdateCourierRequest
{
    [Required]
    public bool HasSla { get; set; }
}