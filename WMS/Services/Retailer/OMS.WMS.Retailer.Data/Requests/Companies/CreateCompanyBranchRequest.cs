namespace OMS.WMS.Retailer.Data.Requests.Companies;

public class CreateCompanyBranchRequest : CreateCompanyRequest
{
    public Guid ParentCompanyId { get; set; }
    public Guid? BillToParentCompanyId { get; set; }
    public string HeadOfficeCompId { get; set; }
    public string RefCompanyId { get; set; }
}