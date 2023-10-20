
namespace OMS.WMS.Company.Data.Responses.Companies;

using BuildingBlocks.Domain.Enums;

public class CompanyProfileResponse : BuildingBlocks.Domain.Models.CompanyDto
{
    public Guid CompanyId => base.Id;

    private CompanyTypeEnum CompanyTypeEnum;
    public CompanyTypeEnum CompanyContext
    {         
        get
        {
            if (this.RetailerProfile != null)
                CompanyTypeEnum = CompanyTypeEnum.Retailer;
            if (this.Supplier != null)
                CompanyTypeEnum = CompanyTypeEnum.Supplier;
            if (this.Courier != null)
                CompanyTypeEnum = CompanyTypeEnum.Courier;

            return CompanyTypeEnum;
        }
        set { CompanyTypeEnum = value; }
    }
    private string CompanyContextDesc_;
    public string CompanyContextDesc
    {
        get
        {
            if (this.RetailerProfile != null)
                CompanyContextDesc_ = "Retailer";
            if (this.Supplier != null)
                CompanyContextDesc_ = "Supplier";
            if (this.Courier != null)
                CompanyContextDesc_ = "Courier";

            return CompanyContextDesc_;
        }
        set { CompanyContextDesc_ = value;}
    }

    public string RetailerId { get; set; }
    public string RetailerCode { get; set; }
    public string SupplierCode { get; set; }
    public string SupplierName { get; set; }
    public string CourierCode { get; set; }
    public string CourierName { get; set; }
    
    public string RegionCode { get; set; }
    public string RegionDescription { get; set; }
    public string RouteCode { get; set; }
    public string RouteDescription { get; set; }
}