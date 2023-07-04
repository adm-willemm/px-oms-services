using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Retailer.Service.Query;

public record GetRetailerByRetailerIdQuery(string RetailerId) : IRequest<BaseApiResponse<RetailerProfileResponse>> { }