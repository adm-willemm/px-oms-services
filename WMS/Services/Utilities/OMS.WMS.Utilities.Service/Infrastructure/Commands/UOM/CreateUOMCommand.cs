
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateUOMCommand(BuildingBlocks.Domain.Models.UOMDto model) : IRequest<OMSResponse> { }