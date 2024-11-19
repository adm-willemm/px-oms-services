
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Service.Command.CRMCaseWorkflow;

public record CreateCRMCaseWorkflowCommand(BuildingBlocks.Domain.Models.CRMCaseWorkflowDto model) : IRequest<OMSResponse> { }