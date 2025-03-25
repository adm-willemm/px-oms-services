
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCurrencyCommand(BuildingBlocks.Domain.Models.CurrencyDto model) : IRequest<OMSResponse> { }