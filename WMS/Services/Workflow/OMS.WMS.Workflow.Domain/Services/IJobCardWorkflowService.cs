namespace OMS.WMS.Workflow.Domain.Services;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Workflow.Domain.Models.Requests;
using Entities = BuildingBlocks.Domain.Entities;

public interface IJobCardWorkflowService
{
    Task<List<Entities.JobCardWorkflowAction>> GetWorkflowActions();
    Task<List<Entities.JobCardWorkflowAction>> GetWorkflowActions(Guid cid);
    Task<JobCardWorkflow> GetCurrentWorkflowStep(Guid stid, CancellationToken token = default);
    Task<Entities.JobCard?> GetJobCard(Guid id, CancellationToken token = default);
    Task<ProcessWorkflowResponse> ProcessWorkflow(Models.Commands.ProcessJobCardWorkflowCommand cmd, CancellationToken token = default);

    Task<Entities.JobCardWorkflow> AddJobCardWorkflow(Entities.JobCardWorkflow model);
    Task<bool> UpdateJobCardWorkflow(Entities.JobCardWorkflow model);

    Task<Entities.JobCardWorkflow> GetJobCardWorkflowById(Guid cid);

    Task<List<Entities.JobCardWorkflow>> GetJobCardWorkflows();

    Task<PageData<JobCardWorkflow>> GetAllJobCardWorkFlows(PaginationModel pagination, GetJobCardWorkflowsFilter filter, CancellationToken token = default);
}