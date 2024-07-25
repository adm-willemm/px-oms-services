
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateGroupOptionCommand(BuildingBlocks.Domain.Models.GroupOptionDto model) : IRequest<OMSResponse>;