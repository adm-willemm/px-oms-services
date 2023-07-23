using OMS.WMS.Retailer.Data.Requests.Retailer;

namespace OMS.WMS.Retailer.Service.Command.Retailer;

public record CreateTellerCommand(CreateTellerRequest CreateTellerRequest, Guid RetailerId) : IRequest<OMSResponse> { }