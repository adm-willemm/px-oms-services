
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateTellerTypeCommand(BuildingBlocks.Domain.Models.TellerTypeDto model) : IRequest<OMSResponse> { }