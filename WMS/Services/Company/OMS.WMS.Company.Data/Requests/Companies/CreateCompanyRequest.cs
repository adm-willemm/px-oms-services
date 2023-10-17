namespace OMS.WMS.Company.Data.Requests.Companies;

public class CreateCompanyRequest
{      
    public int CompanyTypeId { get; set; }
    public string CKRegNo { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string CompanyName { get; set; } = null!;
    public string TradingAs { get; set; } = null!;
    public string RefCompanyId { get; set; } = null!;
    public Guid RegionId { get; set; }
    public string BusinessCategory { get; set; } = null!;
    public bool IsVatRegistered { get; set; }
    public string VatRegNumber { get; set; } = null!;
    public string TaxName { get; set; } = null!;
    public string MerchantId { get; set; } = null!;
    public string SequenceNumber { get; set; }
    public string LibraryDir { get; set; } = null!;
    public bool BBBEECertificate { get; set; }
    public bool BBBEEAffidavit { get; set; }
    public int BBBEECertificateLevel { get; set; }
    public int BBBEEAffidavitLevel { get; set; }
    public DateTimeOffset? BBBEECertificateDate { get; set; }
    public DateTimeOffset? BBBEECertificateExpiryDate { get; set; }
    public DateTimeOffset? BBBEEAffidavitDate { get; set; }
    public DateTimeOffset? BBBEEAffidavitExpiryDate { get; set; }
    public string EvoClientId { get; set; }
    public string EvoIntegrated { get; set; }
    public bool IsExported { get; set; }
    public int RouteId { get; set; }
    private readonly bool isActive;
    public virtual bool IsActive
    {
        get { return isActive; }
    }
    private readonly bool isDeleted;
    public virtual bool IsDeleted
    {
        get { return isDeleted; }
    }
    public CreateCompanyRequest()
    {
        isActive = true;
        isDeleted = false;
    }
}