
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateB2BChannelCommand(BuildingBlocks.Domain.Models.B2BChannelDto model) : IRequest<OMSResponse> { }