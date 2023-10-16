namespace OMS.WMS.Company.Data.Requests.Companies;

public class CreateCompanyContactPersonRequest
{
    public Guid PersonId { get; set; }
    public int ContactTypeId { get; set; }
    public bool IsPrimary { get; set; }
    public Guid CompanyId { get; set; }
}