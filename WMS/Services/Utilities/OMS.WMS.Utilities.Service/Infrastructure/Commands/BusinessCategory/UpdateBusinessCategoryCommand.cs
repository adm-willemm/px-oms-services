
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateBusinessCategoryCommand(BuildingBlocks.Domain.Models.BusinessCategoryDto model) : IRequest<OMSResponse>;