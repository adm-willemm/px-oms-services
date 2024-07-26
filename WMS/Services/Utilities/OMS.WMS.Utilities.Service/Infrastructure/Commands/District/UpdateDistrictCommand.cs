
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateDistrictCommand(BuildingBlocks.Domain.Models.DistrictDto model) : IRequest<OMSResponse>;