
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateProvinceCommand(BuildingBlocks.Domain.Models.ProvinceDto model) : IRequest<OMSResponse> { }