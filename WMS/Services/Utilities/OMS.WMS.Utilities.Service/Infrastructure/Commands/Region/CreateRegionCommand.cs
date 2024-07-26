
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateRegionCommand(BuildingBlocks.Domain.Models.RegionDto model) : IRequest<OMSResponse> { }