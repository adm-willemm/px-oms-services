using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Warehouse.Data.Requests.Courier;

public class CreateCourierRequest
{
    [Required]
    public bool HasSla { get; set; }
}