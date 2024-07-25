
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateTellerTypeCommand(BuildingBlocks.Domain.Models.TellerTypeDto model) : IRequest<OMSResponse>;