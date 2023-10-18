namespace OMS.WMS.Company.Data.Requests.Companies;

public class CreateCompanyBranchRequest : CreateCompanyRequest
{
    public new string HeadOfficeCompId { get; set; }
    public new Guid ParentCompanyId { get; set; }
}