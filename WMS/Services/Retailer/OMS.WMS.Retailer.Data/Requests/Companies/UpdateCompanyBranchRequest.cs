namespace OMS.WMS.Retailer.Data.Requests.Companies;

public class UpdateCompanyBranchRequest : UpdateCompanyRequest
{
    public Guid? BillToParentCompanyId { get; set; }
    public string HeadOfficeCompId { get; set; }
    public string RefCompanyId { get; set; }
}