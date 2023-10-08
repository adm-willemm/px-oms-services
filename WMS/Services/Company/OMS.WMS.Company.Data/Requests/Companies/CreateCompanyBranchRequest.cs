namespace OMS.WMS.Company.Data.Requests.Companies;

public class CreateCompanyBranchRequest : CreateCompanyRequest
{
    public Guid? BillToParentCompanyId { get; set; }
    public string HeadOfficeCompId { get; set; }
}