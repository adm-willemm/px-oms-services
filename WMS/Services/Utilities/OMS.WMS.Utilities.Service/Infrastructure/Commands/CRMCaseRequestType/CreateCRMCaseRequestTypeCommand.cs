
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateCRMCaseRequestTypeCommand(BuildingBlocks.Domain.Models.CRMCaseRequestTypeDto model) : IRequest<OMSResponse> { }