
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCurrencyCommand(BuildingBlocks.Domain.Models.CurrencyDto model) : IRequest<OMSResponse>;