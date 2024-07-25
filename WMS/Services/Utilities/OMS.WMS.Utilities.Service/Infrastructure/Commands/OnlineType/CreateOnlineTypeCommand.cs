
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateOnlineTypeCommand(BuildingBlocks.Domain.Models.OnlineTypeDto model) : IRequest<OMSResponse> { }