namespace OMS.WMS.Company.Data.Requests.Retailer;

public class CreateTellerRequest
{
    public Guid RetailerId { get; set; }
    public string TellerNumber { get; set; } = null!;
    public string TellerType { get; set; } = null!;
    public string TemplateName { get; set; } = null!;
    public string DefaultLangCode { get; set; } = null!;
    public string FinancialClass { get; set; } = null!;
    public bool IsSST { get; set; } = false;
    private readonly bool isActive;
    public bool IsActive
    {
        get { return isActive; }
    }
    private readonly bool isDeleted;
    public bool IsDeleted
    {
        get { return isDeleted; }
    }
    public CreateTellerRequest()
    {
        isActive = true;
        isDeleted = false;
    }
}