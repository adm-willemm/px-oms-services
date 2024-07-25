
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateCRMCaseRequestTypeCommand(BuildingBlocks.Domain.Models.CRMCaseRequestTypeDto model) : IRequest<OMSResponse>;