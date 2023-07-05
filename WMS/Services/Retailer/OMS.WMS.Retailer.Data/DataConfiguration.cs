using BuildingBlocks.Domain;
using OMS.WMS.Retailer.Data.Requests;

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
}