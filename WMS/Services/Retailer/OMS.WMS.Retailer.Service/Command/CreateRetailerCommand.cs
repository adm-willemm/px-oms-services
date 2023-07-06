using OMS.WMS.Retailer.Data.Requests;

namespace OMS.WMS.Retailer.Service.Command;

public record CreateRetailerCommand(CreateRetailerProfileRequest CreateRetailerProfileRequest) : IRequest<BaseApiResponse<CreateRetailerProfileResponse>> { }