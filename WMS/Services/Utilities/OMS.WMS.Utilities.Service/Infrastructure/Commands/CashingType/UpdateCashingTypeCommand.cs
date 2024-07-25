
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCashingTypeCommand(BuildingBlocks.Domain.Models.CashingTypeDto model) : IRequest<OMSResponse>;