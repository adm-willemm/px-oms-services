
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCountryCommand(BuildingBlocks.Domain.Models.CountryDto model) : IRequest<OMSResponse>;