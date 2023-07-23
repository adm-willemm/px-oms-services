using OMS.WMS.Retailer.Data.Requests.Retailer;

namespace OMS.WMS.Retailer.Service.Command.Retailer;

public record CreateTerminalCommand(CreateTerminalRequest CreateTerminalRequest, Guid RetailerId) : IRequest<OMSResponse> { }