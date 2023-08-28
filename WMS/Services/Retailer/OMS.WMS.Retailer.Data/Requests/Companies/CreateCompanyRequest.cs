using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Retailer.Data.Requests.Companies;

public class CreateCompanyRequest
{
    public int CompanyTypeId { get; set; }  
    public string CKRegNo { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string RetailerName { get; set; } = null!;
    [Required]
    public string RefCompanyId { get; set; }
    public string TradingAs { get; set; } = null!;
    public Guid RegionId { get; set; }      
    public string BusinessCategory { get; set; } = null!;
    public bool IsVatRegistered { get; set; }
    public string VatRegNumber { get; set; } = null!;
    public string TaxName { get; set; } = null!;
    public string MerchantId { get; set; } = null!;          
    public string SequenceNumber { get; set; }
    public string LibraryDir { get; set; } = null!;
    public string BBBEECertificate { get; set; }
    public string BBBEEAffidavit { get; set; }
    public string EvoClientId { get; set; }
    public string EvoIntegrated { get; set; }
    public bool IsExported { get; set; }
}