
namespace OMS.WMS.Company.Service.Command.Retailer;

public record CreateTerminalCommand(BuildingBlocks.Domain.Models.RetailerTerminalDto model) : IRequest<OMSResponse> { }