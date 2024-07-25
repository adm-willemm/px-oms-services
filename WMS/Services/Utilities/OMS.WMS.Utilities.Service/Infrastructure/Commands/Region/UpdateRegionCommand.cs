
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateRegionCommand(BuildingBlocks.Domain.Models.RegionDto model) : IRequest<OMSResponse>;