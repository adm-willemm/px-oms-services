namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public record UpdateCaseCommand(BuildingBlocks.Domain.Models.CRMCaseDto model) : IRequest<OMSResponse>;