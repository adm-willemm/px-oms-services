
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateGroupOptionCommand(BuildingBlocks.Domain.Models.GroupOptionDto model) : IRequest<OMSResponse> { }