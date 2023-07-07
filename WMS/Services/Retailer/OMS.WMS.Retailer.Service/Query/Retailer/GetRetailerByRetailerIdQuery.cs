using BuildingBlocks.Domain;

namespace OMS.WMS.Retailer.Service.Query.Retailer;

public record GetRetailerByRetailerIdQuery(string RetailerId) : IRequest<BaseApiResponse<RetailerProfileDto>> { }