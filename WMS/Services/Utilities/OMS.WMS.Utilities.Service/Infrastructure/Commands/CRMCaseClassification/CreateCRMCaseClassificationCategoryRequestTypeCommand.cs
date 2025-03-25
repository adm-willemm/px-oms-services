
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCRMCaseClassificationCategoryRequestTypeCommand(BuildingBlocks.Domain.Models.CRMCaseClassificationCategoryRequestTypeDto model) : IRequest<OMSResponse> { }