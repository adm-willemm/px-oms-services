using OMS.WMS.Company.Data.Requests.Retailer;

namespace OMS.WMS.Company.Service.Command.Retailer;

public record CreateTerminalCommand(CreateTerminalRequest CreateTerminalRequest) : IRequest<OMSResponse> { }