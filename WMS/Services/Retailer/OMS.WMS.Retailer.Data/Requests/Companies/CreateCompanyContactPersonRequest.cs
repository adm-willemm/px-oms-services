namespace OMS.WMS.Retailer.Data.Requests.Companies;

public class CreateCompanyContactPersonRequest
{
    public Guid CompanyId { get; set; }

    public Guid PersonId { get; set; }

    public int ContactTypeId { get; set; }

    public bool IsPrimary { get; set; }
}