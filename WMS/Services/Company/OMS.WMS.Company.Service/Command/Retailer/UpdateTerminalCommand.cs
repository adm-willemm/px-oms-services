
namespace OMS.WMS.Company.Service.Command.Retailer;

public record UpdateTerminalCommand(BuildingBlocks.Domain.Models.RetailerTerminalDto model) : IRequest<OMSResponse>;