using OMS.WMS.Retailer.Data.Requests.Retailers;

namespace OMS.WMS.Retailer.Service.Command.Retailer;

public record UpdateTerminalCommand(UpdateTerminalRequest UpdateTerminalRequest, Guid RetailerId) : IRequest<OMSResponse>;