
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCRMCaseClassificationCommand(BuildingBlocks.Domain.Models.CRMCaseClassificationDto model) : IRequest<OMSResponse> { }