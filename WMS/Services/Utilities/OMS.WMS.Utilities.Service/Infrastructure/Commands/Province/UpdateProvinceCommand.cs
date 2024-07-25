
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateProvinceCommand(BuildingBlocks.Domain.Models.ProvinceDto model) : IRequest<OMSResponse>;