using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Retailer.Data.Requests.Companies;

public class CreateCompanyRequest
{
    public int CompanyTypeId { get; set; } = 1;
    [Required]
    public string CKRegNo { get; set; } = null!;
    [Required]
    public string Code { get; set; } = null!;
    [Required]
    public string RetailerName { get; set; } = null!;
    [Required]
    public string RefCompanyId { get; set; }
    [Required]
    public string TradingAs { get; set; } = null!;
    public Guid RegionId { get; set; } = Guid.Parse("0DF72D06-DC9E-ED11-9801-A0E70BCD5C71");
    [Required]
    public string BusinessCategory { get; set; } = null!;
    [Required]
    public bool IsVatRegistered { get; set; }
    [Required]
    public string VatRegNumber { get; set; } = null!;
    [Required]
    public string TaxName { get; set; } = null!;
    [Required]
    public string MerchantId { get; set; } = null!;
    [Required]
    public string SequenceNumber { get; set; }
    [Required]
    public string LibraryDir { get; set; } = null!;
    [Required]
    public string BBBEECertificate { get; set; }
    [Required]
    public string BBBEEAffidavit { get; set; }
    [Required]
    public string EvoClientId { get; set; }
    [Required]
    public string EvoIntegrated { get; set; }
    [Required]
    public bool IsExported { get; set; }
}