using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Retailer.Data.Requests.Suppliers;

public class UpdateSupplierRequest
{
    [Required]
    public string Code { get; set; }
    [Required]
    public string Description { get; set; }
}