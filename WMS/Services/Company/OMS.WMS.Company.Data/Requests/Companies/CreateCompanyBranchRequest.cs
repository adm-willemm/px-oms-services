namespace OMS.WMS.Company.Data.Requests.Companies;

public class CreateCompanyBranchRequest : CreateCompanyRequest
{
    public string HeadOfficeCompId { get; set; }
    public Guid ParentCompanyId { get; set; }
    private readonly bool isActive;
    public override bool IsActive
    {
        get { return isActive; }
    }
    private readonly bool isDeleted;
    public override bool IsDeleted
    {
        get { return isDeleted; }
    }
    public CreateCompanyBranchRequest()
    {
        isActive = true;
        isDeleted = false;
    }
}