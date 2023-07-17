namespace OMS.WMS.Retailer.Data.Responses.Companies;

public class CreateCompanyResponse
{
    public Guid? ParentCompanyId { get; set; }
    public Guid? BillToParentCompanyId { get; set; }
    public int CompanyTypeId { get; set; } = 100;
    public string CKRegNo { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string RetailerName { get; set; } = null!;
    public string TradingAs { get; set; } = null!;
    public Guid RegionId { get; set; }
    public string RefCompanyId { get; set; } = null!;
    public string BusinessCategory { get; set; } = null!;
    public bool IsVatRegistered { get; set; }
    public string VatRegNumber { get; set; } = null!;
    public string TaxName { get; set; } = null!;
    public string MerchantId { get; set; } = null!;
    public string HeadOfficeCompId { get; set; }
    public string SequenceNumber { get; set; }
    public string LibraryDir { get; set; } = null!;
    public string BBBEECertificate { get; set; }
    public string BBBEEAffidavit { get; set; }
    public string EvoClientId { get; set; }
    public string EvoIntegrated { get; set; }
    public bool IsExported { get; set; }
}