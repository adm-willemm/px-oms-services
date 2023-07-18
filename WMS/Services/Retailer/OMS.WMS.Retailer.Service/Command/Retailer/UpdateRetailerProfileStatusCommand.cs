using OMS.WMS.Retailer.Data.Requests.Retailers;

namespace OMS.WMS.Retailer.Service.Command.Retailer;

public record UpdateRetailerProfileStatusCommand(UpdateRetailerStatusRequest UpdateRetailerStatusRequest, Guid RetailerId) : IRequest<BaseApiResponse<bool>> { }