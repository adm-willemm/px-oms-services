using OMS.WMS.Retailer.Data.Requests.Retailers;

namespace OMS.WMS.Retailer.Service.Command.Retailer;

public record UpdateTellerStatusCommand(UpdateTellerStatusRequest UpdateTellerStatusRequest, Guid TellerId, Guid RetailerId) : IRequest<OMSResponse>;