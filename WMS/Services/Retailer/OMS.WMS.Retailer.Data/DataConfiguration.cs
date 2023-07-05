using BuildingBlocks.Domain;
using OMS.WMS.Retailer.Data.Requests;
using OMS.WMS.Retailer.Data.Responses;

namespace OMS.WMS.Retailer.Data;

public static class DataConfiguration
{
    public static RetailerProfileDto ToRetailerDto(this CreateRetailerProfileRequest request)
    => new()
    {
         CompanyId = request.CompanyId,
         RetailerTypeId = request.RetailerTypeId,
         FinancialClassId = request.FinancialClassId,
         IsAutoCash = request.IsAutoCashedTicket,
    };

    public static CreateRetailerProfileResponse ToCreateRetailerResponse(this RetailerProfileDto retailerProfile)
    => new()
    {
           RetailerId = retailerProfile.RetailerId,
    };
}