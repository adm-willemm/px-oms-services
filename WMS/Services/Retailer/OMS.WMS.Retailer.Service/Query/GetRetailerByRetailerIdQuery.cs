using BuildingBlocks.Domain;

namespace OMS.WMS.Retailer.Service.Query;

public record GetRetailerByRetailerIdQuery(string RetailerId) : IRequest<BaseApiResponse<RetailerProfileDto>> { }