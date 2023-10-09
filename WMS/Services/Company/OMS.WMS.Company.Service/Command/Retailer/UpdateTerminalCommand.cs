using OMS.WMS.Company.Data.Requests.Retailers;

namespace OMS.WMS.Company.Service.Command.Retailer;

public record UpdateTerminalCommand(UpdateTerminalRequest UpdateTerminalRequest, Guid RetailerId) : IRequest<OMSResponse>;