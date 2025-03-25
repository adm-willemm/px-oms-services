
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCRMCaseClassificationCommand(BuildingBlocks.Domain.Models.CRMCaseClassificationDto model) : IRequest<OMSResponse>;