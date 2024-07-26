
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateDesignationCommand(BuildingBlocks.Domain.Models.DesignationDto model) : IRequest<OMSResponse>;