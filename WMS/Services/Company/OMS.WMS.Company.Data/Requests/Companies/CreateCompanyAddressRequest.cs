namespace OMS.WMS.Company.Data.Requests.Companies;

public class CreateCompanyAddressRequest
{
    public Guid AddressId { get; set; }
    public int AddressTypeId { get; set; }
    public bool IsPrimary { get; set; } = false;
    public Guid CompanyId { get; set; }
}