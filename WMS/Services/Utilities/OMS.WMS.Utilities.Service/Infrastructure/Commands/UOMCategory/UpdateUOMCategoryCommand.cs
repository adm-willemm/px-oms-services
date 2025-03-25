
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateUOMCategoryCommand(BuildingBlocks.Domain.Models.UOMCategoryDto model) : IRequest<OMSResponse>;