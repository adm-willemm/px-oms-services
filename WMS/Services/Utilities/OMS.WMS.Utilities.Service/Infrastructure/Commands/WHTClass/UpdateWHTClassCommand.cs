
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateWHTClassCommand(BuildingBlocks.Domain.Models.WHTClassDto model) : IRequest<OMSResponse>;