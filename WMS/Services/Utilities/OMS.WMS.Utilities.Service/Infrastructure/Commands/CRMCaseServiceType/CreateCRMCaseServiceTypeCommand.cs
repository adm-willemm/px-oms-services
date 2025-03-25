
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCRMCaseServiceTypeCommand(BuildingBlocks.Domain.Models.CRMCaseServiceTypeDto model) : IRequest<OMSResponse> { }