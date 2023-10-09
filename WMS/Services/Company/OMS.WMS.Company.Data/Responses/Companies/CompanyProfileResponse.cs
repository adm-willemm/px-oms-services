using BuildingBlocks.Domain.Enums;
using OMS.WMS.Company.Data.Responses.Courier;
using OMS.WMS.Company.Data.Responses.Regions;
using OMS.WMS.Company.Data.Responses.Retailers;
using OMS.WMS.Company.Data.Responses.Supplier;

namespace OMS.WMS.Company.Data.Responses.Companies;

public class CompanyProfileResponse
{
    public Guid CompanyId { get; set; }
    public Guid? ParentCompanyId { get; set; }
    public Guid? BillToParentCompanyId { get; set; }
    public int CompanyTypeId { get; set; }
    public string CKRegNo { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string RetailerName { get; set; } = null!;
    public string TradingAs { get; set; } = null!;
    public Guid? RegionId { get; set; }
    public string RefCompanyId { get; set; } = null!;
    public string BusinessCategory { get; set; } = null!;
    public bool IsVatRegistered { get; set; }
    public string VatRegNumber { get; set; } = null!;
    public string TaxName { get; set; } = null!;
    public string MerchantId { get; set; } = null!;
    public string HeadOfficeCompId { get; set; }
    public string SequenceNumber { get; set; }
    public string LibraryDir { get; set; }
    public bool BBBEECertificate { get; set; }
    public CompanyTypeEnum CompanyContext { get; set; } = CompanyTypeEnum.None;
    public bool BBBEEAffidavit { get; set; }
    public string EvoClientId { get; set; }
    public string EvoIntegrated { get; set; }
    public bool IsExported { get; set; }  
    public CompanyTypeResponse CompanyType { get; set; }
    public CourierResponse Courier { get; set; }
    public RegionResponse Region { get; set; }
    public RetailerProfileResponse RetailerProfile { get; set; }
    public SupplierResponse Supplier { get; set; }
    public bool IsActive { get; set; }
} 