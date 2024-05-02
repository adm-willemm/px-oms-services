namespace OMS.WMS.Workflow.Domain.Services;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Workflow.Domain.Models.Requests;
using Entities = BuildingBlocks.Domain.Entities;

public interface IWorkflowsTypeService
{
    Task<List<WorkflowResponse>> GetWorkflows();
}