
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateWHTTypeCommand(BuildingBlocks.Domain.Models.WHTTypeDto model) : IRequest<OMSResponse>;