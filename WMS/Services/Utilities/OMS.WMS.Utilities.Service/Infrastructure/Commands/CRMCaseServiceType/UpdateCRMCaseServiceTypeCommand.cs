
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCRMCaseServiceTypeCommand(BuildingBlocks.Domain.Models.CRMCaseServiceTypeDto model) : IRequest<OMSResponse>;