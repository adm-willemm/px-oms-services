using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Warehouse.Data.Requests.Courier;

public class UpdateCourierRequest
{
    [Required]
    public bool HasSla { get; set; }
}