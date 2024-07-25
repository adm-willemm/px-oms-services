
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCountryCommand(BuildingBlocks.Domain.Models.CountryDto model) : IRequest<OMSResponse> { }