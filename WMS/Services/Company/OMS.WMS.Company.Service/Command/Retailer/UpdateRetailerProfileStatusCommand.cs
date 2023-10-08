using OMS.WMS.Company.Data.Requests.Retailers;

namespace OMS.WMS.Company.Service.Command.Retailer;

public record UpdateRetailerProfileStatusCommand(UpdateRetailerStatusRequest UpdateRetailerStatusRequest, Guid RetailerId) : IRequest<OMSResponse>;