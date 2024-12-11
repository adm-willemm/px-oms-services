
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCRMCaseClassificationCategoryRequestTypeCommand(BuildingBlocks.Domain.Models.CRMCaseClassificationCategoryRequestTypeDto model) : IRequest<OMSResponse>;