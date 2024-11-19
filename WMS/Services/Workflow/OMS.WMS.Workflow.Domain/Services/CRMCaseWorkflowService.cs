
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


public class CRMCaseWorkflowService : ICRMCaseWorkflowService
{
    private readonly Data.OMSWMSDbContext _context;

    private readonly IRepositoryService<CRMCaseWorkflow> _CRMCaseWorkflowRepository;
    public CRMCaseWorkflowService(Data.OMSWMSDbContext ctxt, IRepositoryService<CRMCaseWorkflow> CRMCaseWorkflowRepository)
    {
        _context = ctxt;
        _CRMCaseWorkflowRepository = CRMCaseWorkflowRepository;
    }

    public async Task<CRMCaseWorkflow> AddCRMCaseWorkflow(CRMCaseWorkflow model)
     => await _CRMCaseWorkflowRepository.InsertAsync(model);

    public async Task<bool> UpdateCRMCaseWorkflow(CRMCaseWorkflow model)
     => await _CRMCaseWorkflowRepository.UpdateAsync(model);

    public async Task<List<Entities.CRMCaseWorkflowAction>> GetWorkflowActions()
    {
        return await _context.CRMCaseWorkflowActions.Where(e => e.IsActive).ToListAsync();
    }

    public async Task<List<Entities.CRMCaseWorkflow>> GetCRMCaseWorkflows()
    {
        return await _context.CRMCaseWorkflows
            .Where(e => e.IsActive).ToListAsync();
    }

    public async Task<Entities.CRMCaseWorkflow> GetCRMCaseWorkflowById(Guid cid)
    {
        return await _context.CRMCaseWorkflows.AsNoTracking().Where(e => e.Id == cid).FirstOrDefaultAsync();
    }
    public async Task<List<Entities.CRMCaseWorkflowAction>> GetWorkflowActions(Guid stid)
    {
        try
        {
            return await (from jc in _context.CRMCases
                          join jcwf in _context.CRMCaseWorkflows on jc.CurrentStatusId equals jcwf.FromStatusId
                          join jcwfa in _context.CRMCaseWorkflowActions on jcwf.CRMCaseWorkFlowActionId equals jcwfa.Id
                          where jc.Id == stid && !jc.IsDeleted &&
                                jcwf.CRMCaseTypeId == jc.CRMCaseTypeId &&
                                jcwf.IsActive && jcwfa.IsActive
                          select jcwfa
                         ).Distinct().ToListAsync();
        }
        catch (Exception ex)
        {
            throw;
        }
    }
    public async Task<Entities.CRMCaseWorkflow> GetCurrentWorkflowStep(Guid stid, CancellationToken token = default)
    {
        //  fetch specified item instance
        var instance = await _context.CRMCases.SingleAsync(c => c.Id.Equals(stid));
        //  find related workflow step
        return await _context.CRMCaseWorkflows
                                .SingleAsync(e =>
                                        e.CRMCaseTypeId == instance.CRMCaseTypeId &&
                                        e.ToStatusId == instance.CurrentStatusId, token);
    }
    public async Task<Entities.CRMCase?> GetCRMCase(Guid id, CancellationToken token = default)
    {
        return await _context.CRMCases
                                .AsNoTracking()
                                .Include(e => e.CRMCaseType)
                                .SingleAsync(e => e.Id == id);
    }
    public async Task<BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse> ProcessWorkflow(Models.Commands.ProcessCRMCaseWorkflowCommand cmd, CancellationToken token = default)
    {
        var model = System.Text.Json.JsonSerializer.Serialize(cmd.request.Adapt<Models.Requests.ProcessWorkflowItemJson>());
        try
        {
            var result = (await _context.ProcessWorkflowProcedureResult
                                            .FromSqlInterpolated($"EXEC wrkflw.ProcessCRMCaseWorkflow @ProcessWorkflowModel={model}")
                                            .ToListAsync(token)).FirstOrDefault();

            return result ?? new BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse { ResultId = 0, Code = "ERROR", Description = "No response from stored procedure." };
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<PageData<CRMCaseWorkflow>> GetAllCRMCaseWorkFlows(PaginationModel pagination, GetCRMCaseWorkflowsFilter filter, CancellationToken token = default)
    {
        Expression<Func<CRMCaseWorkflow, bool>> query_filter = BuildFilterParams(filter);
        return await this._CRMCaseWorkflowRepository.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendCRMCaseWorkflowIncludes(),
                                pagination.SortBy, token);
    }

    private static Expression<Func<CRMCaseWorkflow, bool>> BuildFilterParams(GetCRMCaseWorkflowsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        Expression<Func<CRMCaseWorkflow, bool>> predicate = e => true;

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

        if (filter.CRMCaseTypeId.HasValue && filter.CRMCaseTypeId.Value != null)
        {
            predicate = predicate.And(e => e.CRMCaseTypeId == filter.CRMCaseTypeId.Value);
        }

        if (filter.CRMCaseWorkFlowActionId.HasValue && filter.CRMCaseWorkFlowActionId.Value != null)
        {
            predicate = predicate.And(e => e.CRMCaseWorkFlowActionId == filter.CRMCaseWorkFlowActionId.Value);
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

        if (filter.CanEdit.HasValue && filter.CanEdit.Value != null)
        {
            predicate = predicate.And(e => e.CanEdit == filter.CanEdit.Value);
        }

        return predicate;
    }
}