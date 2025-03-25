
using BuildingBlocks.Domain.Models.Response;
using MediatR;
namespace OMS.WMS.Workflow.Service.Command.CRMCaseWorkflow;


public record UpdateCRMCaseWorkflowCommand(BuildingBlocks.Domain.Models.CRMCaseWorkflowDto model) : IRequest<OMSResponse> { }