using BuildingBlocks.Domain;

namespace OMS.WMS.Retailer.Service.Command;

public record CreateRetailerCommand(RetailerProfileDto CreateRetailerProfileRequest) : IRequest<BaseApiResponse<CreateRetailerProfileResponse>> { }