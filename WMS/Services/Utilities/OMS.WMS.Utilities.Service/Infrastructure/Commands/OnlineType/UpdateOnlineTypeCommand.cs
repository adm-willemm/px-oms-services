
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateOnlineTypeCommand(BuildingBlocks.Domain.Models.OnlineTypeDto model) : IRequest<OMSResponse>;