
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateTerminalTypeCommand(BuildingBlocks.Domain.Models.TerminalTypeDto model) : IRequest<OMSResponse>;