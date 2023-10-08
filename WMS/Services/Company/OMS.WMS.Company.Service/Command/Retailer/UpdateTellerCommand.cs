using OMS.WMS.Company.Data.Requests.Retailers;

namespace OMS.WMS.Company.Service.Command.Retailer;

public record UpdateTellerCommand(UpdateTellerRequest UpdateTellerRequest, Guid TellerId, Guid RetailerId) : IRequest<OMSResponse>;