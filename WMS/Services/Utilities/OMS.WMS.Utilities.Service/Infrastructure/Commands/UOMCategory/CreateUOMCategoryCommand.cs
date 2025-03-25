
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateUOMCategoryCommand(BuildingBlocks.Domain.Models.UOMCategoryDto model) : IRequest<OMSResponse> { }