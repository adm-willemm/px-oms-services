
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateDesignationCommand(BuildingBlocks.Domain.Models.DesignationDto model) : IRequest<OMSResponse> { }