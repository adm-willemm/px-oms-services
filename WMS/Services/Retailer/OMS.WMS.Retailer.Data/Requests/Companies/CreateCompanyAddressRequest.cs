namespace OMS.WMS.Retailer.Data.Requests.Companies;

public class CreateCompanyAddressRequest
{       
    public Guid AddressId { get; set; }
    public int AddressTypeId { get; set; }
    public bool IsPrimary { get; set; } = false;
}