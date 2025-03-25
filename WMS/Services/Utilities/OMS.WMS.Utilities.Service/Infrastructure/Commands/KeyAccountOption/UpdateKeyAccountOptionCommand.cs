
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateKeyAccountOptionCommand(BuildingBlocks.Domain.Models.KeyAccountOptionDto model) : IRequest<OMSResponse>;