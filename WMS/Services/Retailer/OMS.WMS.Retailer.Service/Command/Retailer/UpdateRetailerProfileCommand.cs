using OMS.WMS.Retailer.Data.Requests.Retailers;

namespace OMS.WMS.Retailer.Service.Command.Retailer;

public record UpdateRetailerProfileCommand(UpdateRetailerProfileRequest UpdateRetailerProfileRequest, Guid CompanyId) : IRequest<OMSResponse>;