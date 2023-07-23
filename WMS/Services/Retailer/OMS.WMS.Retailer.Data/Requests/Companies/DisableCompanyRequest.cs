using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Retailer.Data.Requests.Companies;

public class DisableCompanyRequest
{
    [Required]
    public bool IsActive { get; set; } = false;
}