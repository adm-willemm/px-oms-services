namespace OMS.WMS.Company.Data.Requests.Companies;

public class UpdateCompanyRequest
{
    public Guid CompanyId { get; set; }
    public int CompanyTypeId { get; set; }
    public string CKRegNo { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string CompanyName { get; set; } = null!;
    public string TradingAs { get; set; } = null!;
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
    public string EvoClientId { get; set; }
    public string EvoIntegrated { get; set; }
    public bool IsExported { get; set; }
}