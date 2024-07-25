
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateBusinessCategoryCommand(BuildingBlocks.Domain.Models.BusinessCategoryDto model) : IRequest<OMSResponse> { }