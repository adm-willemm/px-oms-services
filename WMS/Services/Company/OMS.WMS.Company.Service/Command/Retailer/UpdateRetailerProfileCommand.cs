using OMS.WMS.Company.Data.Requests.Retailers;

namespace OMS.WMS.Company.Service.Command.Retailer;

public record UpdateRetailerProfileCommand(UpdateRetailerProfileRequest UpdateRetailerProfileRequest, Guid CompanyId) : IRequest<OMSResponse>;