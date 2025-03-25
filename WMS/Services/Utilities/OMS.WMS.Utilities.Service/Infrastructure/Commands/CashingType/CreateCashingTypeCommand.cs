
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCashingTypeCommand(BuildingBlocks.Domain.Models.CashingTypeDto model) : IRequest<OMSResponse> { }