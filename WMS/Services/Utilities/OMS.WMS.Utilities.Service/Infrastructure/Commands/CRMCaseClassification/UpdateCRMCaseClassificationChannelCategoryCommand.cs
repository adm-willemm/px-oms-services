
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCRMCaseClassificationChannelCategoryCommand(BuildingBlocks.Domain.Models.CRMCaseClassificationChannelCategoryDto model) : IRequest<OMSResponse>;