
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateWHTClassCommand(BuildingBlocks.Domain.Models.WHTClassDto model) : IRequest<OMSResponse> { }