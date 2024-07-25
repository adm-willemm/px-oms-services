
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateTerminalTypeCommand(BuildingBlocks.Domain.Models.TerminalTypeDto model) : IRequest<OMSResponse> { }