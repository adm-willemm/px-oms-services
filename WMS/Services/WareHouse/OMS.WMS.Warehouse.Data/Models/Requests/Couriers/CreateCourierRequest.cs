using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Warehouse.Data.Models.Requests.Couriers;

public class CreateCourierRequest
{
    [Required]
    public bool HasSla { get; set; }
}