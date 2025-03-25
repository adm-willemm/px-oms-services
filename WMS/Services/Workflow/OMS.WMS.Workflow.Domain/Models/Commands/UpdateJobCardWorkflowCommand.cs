
using BuildingBlocks.Domain.Models.Response;
using MediatR;
namespace OMS.WMS.Workflow.Service.Command.JobCardWorkflow;


public record UpdateJobCardWorkflowCommand(BuildingBlocks.Domain.Models.JobCardWorkflowDto model) : IRequest<OMSResponse> { }