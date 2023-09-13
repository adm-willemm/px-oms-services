using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Retailer.Data.Requests.Suppliers;

public class CreateSupplierRequest
{
    [Required]
    public string Code { get; set; }
    [Required]
    public string Description { get; set; }
}