
using Entities = BuildingBlocks.Domain.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Data;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Domain.Models;
using System.Linq.Expressions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Extensions;
using System.Linq;

namespace OMS.WMS.Workflow.Domain.Services;


public class JobCardWorkflowService : IJobCardWorkflowService
{
    private readonly Data.OMSWMSDbContext _context;

    private readonly IRepositoryService<JobCardWorkflow> _JobCardWorkflowRepository;
    public JobCardWorkflowService(Data.OMSWMSDbContext ctxt, IRepositoryService<JobCardWorkflow> JobCardWorkflowRepository)
    {
        _context = ctxt;
        _JobCardWorkflowRepository = JobCardWorkflowRepository;
    }

    public async Task<JobCardWorkflow> AddJobCardWorkflow(JobCardWorkflow model)
     => await _JobCardWorkflowRepository.InsertAsync(model);

    public async Task<bool> UpdateJobCardWorkflow(JobCardWorkflow model)
     => await _JobCardWorkflowRepository.UpdateAsync(model);

    public async Task<List<Entities.JobCardWorkflowAction>> GetWorkflowActions()
    {
        return await _context.JobCardWorkflowActions.Where(e => e.IsActive).ToListAsync();
    }

    public async Task<List<Entities.JobCardWorkflow>> GetJobCardWorkflows()
    {
        return await _context.JobCardWorkflows
            .Where(e => e.IsActive).ToListAsync();
    }

    public async Task<Entities.JobCardWorkflow> GetJobCardWorkflowById(Guid cid)
    {
        return await _context.JobCardWorkflows.AsNoTracking().Where(e => e.Id == cid).FirstOrDefaultAsync();
    }
    public async Task<List<Entities.JobCardWorkflowAction>> GetWorkflowActions(Guid stid)
    {
        try
        {
            return await (from jc in _context.JobCards
                          join jcwf in _context.JobCardWorkflows on jc.CurrentStatusId equals jcwf.FromStatusId
                          join jcwfa in _context.JobCardWorkflowActions on jcwf.JobCardWorkflowActionId equals jcwfa.Id
                          where jc.Id == stid && !jc.IsDeleted &&
                                jcwf.JobCardTypeId == jc.JobCardTypeId &&
                                jcwf.IsActive && jcwfa.IsActive
                          select jcwfa
                         ).Distinct().ToListAsync();
        }
        catch (Exception ex)
        {
            throw;
        }
    }
    public async Task<Entities.JobCardWorkflow> GetCurrentWorkflowStep(Guid stid, CancellationToken token = default)
    {
        //  fetch specified item instance
        var instance = await _context.JobCards.SingleAsync(c => c.Id.Equals(stid));
        //  find related workflow step
        return await _context.JobCardWorkflows
                                .SingleAsync(e =>
                                        e.JobCardTypeId == instance.JobCardTypeId &&
                                        e.ToStatusId == instance.CurrentStatusId, token);
    }
    public async Task<Entities.JobCard?> GetJobCard(Guid id, CancellationToken token = default)
    {
        return await _context.JobCards
                                .AsNoTracking()
                                .Include(e => e.JobCardType)
                                .SingleAsync(e => e.Id == id);
    }
    public async Task<BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse> ProcessWorkflow(Models.Commands.ProcessJobCardWorkflowCommand cmd, CancellationToken token = default)
    {
        var model = System.Text.Json.JsonSerializer.Serialize(cmd.request.Adapt<Models.Requests.ProcessWorkflowItemJson>());
        try
        {
            var result = (await _context.ProcessWorkflowProcedureResult
                                            .FromSqlInterpolated($"EXEC wrkflw.ProcessJobCardWorkflow @ProcessWorkflowModel={model}")
                                            .ToListAsync(token)).FirstOrDefault();

            return result ?? new BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse { ResultId = 0, Code = "ERROR", Description = "No response from stored procedure." };
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<PageData<JobCardWorkflow>> GetAllJobCardWorkFlows(PaginationModel pagination, GetJobCardWorkflowsFilter filter, CancellationToken token = default)
    {
        Expression<Func<JobCardWorkflow, bool>> query_filter = BuildFilterParams(filter);
        return await this._JobCardWorkflowRepository.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendJobCardWorkflowIncludes(),
                                pagination.SortBy, token);
    }

    private static Expression<Func<JobCardWorkflow, bool>> BuildFilterParams(GetJobCardWorkflowsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        Expression<Func<JobCardWorkflow, bool>> predicate = e => true;

        if (filter.WorkflowId.HasValue && filter.WorkflowId.Value != null)
        {
            predicate = predicate.And(e => e.WorkflowId == filter.WorkflowId.Value);
        }

        if (filter.IsActive.HasValue && filter.IsActive.Value != null)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrEmpty(filter.ProcessTypeCode))
        {
            predicate = predicate.And(e => e.ProcessTypeCode.Contains(filter.ProcessTypeCode));
        }

        if (!string.IsNullOrEmpty(filter.TypicalRoleType))
        {
            predicate = predicate.And(e => e.TypicalRoleType.Contains(filter.TypicalRoleType));
        }

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.Description));
        }

        if (filter.JobCardTypeId.HasValue && filter.JobCardTypeId.Value != null)
        {
            predicate = predicate.And(e => e.JobCardTypeId == filter.JobCardTypeId.Value);
        }

        if (filter.JobCardWorkflowActionId.HasValue && filter.JobCardWorkflowActionId.Value != null)
        {
            predicate = predicate.And(e => e.JobCardWorkflowActionId == filter.JobCardWorkflowActionId.Value);
        }

        if (filter.FromStatusId.HasValue && filter.FromStatusId.Value != null)
        {
            predicate = predicate.And(e => e.FromStatusId == filter.FromStatusId.Value);
        }

        if (filter.ToStatusId.HasValue && filter.ToStatusId.Value != null)
        {
            predicate = predicate.And(e => e.ToStatusId == filter.ToStatusId.Value);
        }

        if (filter.RequireApproval.HasValue && filter.RequireApproval.Value != null)
        {
            predicate = predicate.And(e => e.RequireApproval == filter.RequireApproval.Value);
        }

        //if (filter.WriteTransaction.HasValue && filter.WriteTransaction.Value != null)
        //{
        //    predicate = predicate.And(e => e.WriteTransaction == filter.WriteTransaction.Value);
        //}

        //if (filter.CanEdit.HasValue && filter.CanEdit.Value != null)
        //{
        //    predicate = predicate.And(e => e.CanEdit == filter.CanEdit.Value);
        //}

        //if (filter.TransactEndPoint.HasValue && filter.TransactEndPoint.Value != null)
        //{
        //    predicate = predicate.And(e => e.TransactEndPoint == filter.TransactEndPoint.Value);
        //}


        return predicate;
    }
}