
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCRMCaseClassificationChannelCategoryCommand(BuildingBlocks.Domain.Models.CRMCaseClassificationChannelCategoryDto model) : IRequest<OMSResponse> { }