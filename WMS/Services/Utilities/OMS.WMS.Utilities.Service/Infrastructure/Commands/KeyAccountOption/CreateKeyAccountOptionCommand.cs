
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateKeyAccountOptionCommand(BuildingBlocks.Domain.Models.KeyAccountOptionDto model) : IRequest<OMSResponse> { }