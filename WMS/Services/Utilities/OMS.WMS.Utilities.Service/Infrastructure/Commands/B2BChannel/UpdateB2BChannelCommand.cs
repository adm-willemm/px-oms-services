
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateB2BChannelCommand(BuildingBlocks.Domain.Models.B2BChannelDto model) : IRequest<OMSResponse>;