namespace OMS.WMS.Retailer.Data.Requests.Companies;

public class CreateCompanyContactPersonRequest
{
    public Guid PersonId { get; set; }
    public int ContactTypeId { get; set; } = 1;
    public bool IsPrimary { get; set; }
}