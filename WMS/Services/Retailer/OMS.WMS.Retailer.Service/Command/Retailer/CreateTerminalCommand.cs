using OMS.WMS.Retailer.Data.Requests.Retailer;

namespace OMS.WMS.Retailer.Service.Command.Retailer;

public record CreateTerminalCommand(List<CreateTerminalRequest> CreateTerminalRequest, Guid RetailerId) : IRequest<BaseApiResponse<bool>> { }