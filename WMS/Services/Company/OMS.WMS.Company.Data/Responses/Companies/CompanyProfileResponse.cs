
namespace OMS.WMS.Company.Data.Responses.Companies;

using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Enums;
using BuildingBlocks.Domain.Models;

public class CompanyProfileResponse : BuildingBlocks.Domain.Models.CompanyDto
{
    public Guid CompanyId => base.Id;

    public CompanyTypeEnum CompanyContextId
    {
        get
        {
            if (this.RetailerProfile != null)
                return CompanyTypeEnum.Retailer;
            if (this.Supplier != null)
                return CompanyTypeEnum.Supplier;
            if (this.Courier != null)
                return CompanyTypeEnum.Courier;

            return CompanyTypeEnum.None;
        }
    }
    public string CompanyContextDesc
    {
        get
        {
            if (this.RetailerProfile != null)
                return "Retailer";
            if (this.Supplier != null)
                return "Supplier";
            if (this.Courier != null)
                return "Courier";

            return string.Empty;
        }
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