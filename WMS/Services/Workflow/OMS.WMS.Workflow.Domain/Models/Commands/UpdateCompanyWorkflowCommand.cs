
using BuildingBlocks.Domain.Models.Response;
using MediatR;
namespace OMS.WMS.Workflow.Service.Command.CompanyWorkflow;


public record UpdateCompanyWorkflowCommand(BuildingBlocks.Domain.Models.CompanyWorkflowDto model) : IRequest<OMSResponse> { }