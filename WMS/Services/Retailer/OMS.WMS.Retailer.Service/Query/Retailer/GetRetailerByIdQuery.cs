using BuildingBlocks.Domain;

namespace OMS.WMS.Retailer.Service.Query.Retailer;

public record GetRetailerByIdQuery(Guid Id) : IRequest<BaseApiResponse<RetailerProfileDto>> { }