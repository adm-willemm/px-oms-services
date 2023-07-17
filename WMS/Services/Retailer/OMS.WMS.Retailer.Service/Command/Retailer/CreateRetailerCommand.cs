using OMS.WMS.Retailer.Data.Requests.Retailer;
using OMS.WMS.Retailer.Data.Responses.Retailers;

namespace OMS.WMS.Retailer.Service.Command.Retailer;

public record CreateRetailerCommand(CreateRetailerProfileRequest CreateRetailerProfileRequest) : IRequest<BaseApiResponse<CreateRetailerProfileResponse>> { }