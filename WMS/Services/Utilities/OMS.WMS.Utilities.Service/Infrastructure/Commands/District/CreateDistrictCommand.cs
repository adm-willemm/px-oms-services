
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateDistrictCommand(BuildingBlocks.Domain.Models.DistrictDto model) : IRequest<OMSResponse> { }