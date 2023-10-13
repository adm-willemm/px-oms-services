namespace OMS.WMS.Company.Data.Requests.Companies;

public class CreateCompanyBranchRequest : CreateCompanyRequest
{
    public string HeadOfficeCompId { get; set; }
    public Guid ParentCompanyId { get; set; }
}