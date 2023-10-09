using OMS.WMS.Company.Data.Requests.Retailers;

namespace OMS.WMS.Company.Service.Command.Retailer;

public record UpdateTellerStatusCommand(UpdateTellerStatusRequest UpdateTellerStatusRequest, Guid TellerId, Guid RetailerId) : IRequest<OMSResponse>;