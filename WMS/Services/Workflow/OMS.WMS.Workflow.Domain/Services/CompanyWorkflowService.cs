
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Domain.Constants;

namespace OMS.WMS.Workflow.Domain.Services;

using Entities = BuildingBlocks.Domain.Entities;

public class CompanyWorkflowService : ICompanyWorkflowService
{
    private readonly Data.OMSWMSDbContext _context;

    private readonly IRepositoryService<CompanyWorkflow> _companyWorkflowRepository;
    private readonly IRepositoryService<CompanyAudit> _companyAuditRepository;
    public CompanyWorkflowService(Data.OMSWMSDbContext ctxt, IRepositoryService<CompanyWorkflow> companyWorkflowRepository, IRepositoryService<CompanyAudit> companyAuditRepository)
    {
        _context = ctxt;
        _companyWorkflowRepository = companyWorkflowRepository;
        _companyAuditRepository = companyAuditRepository;
    }

    public async Task<List<Entities.CompanyWorkflowAction>> GetWorkflowActions()
    {
        return await _context.CompanyWorkflowActions.Where(e => e.IsActive).ToListAsync();
    }
    public async Task<List<Entities.CompanyWorkflowAction>> GetWorkflowActions(Guid cid)
    {
        var company = await _context.Companies.Where(c => c.Id == cid).FirstOrDefaultAsync();

        if (company.ContextId == 4)
        {
            return await (from c in _context.Companies
                          join cwf in _context.CompanyWorkflows on c.CompanyStatusId equals cwf.FromStatusId
                          join cwfa in _context.CompanyWorkflowActions on cwf.CompanyWorkflowActionId equals cwfa.Id
                          where cwf.ProcessTypeCode == "SALES-LEAD" &&
                                c.Id == cid && !c.IsDeleted.Value &&
                                cwf.IsActive && cwfa.IsActive
                          select cwfa
                         ).ToListAsync();
        }
        else
        {
            return await (from c in _context.Companies
                          join cwf in _context.CompanyWorkflows on c.CompanyStatusId equals cwf.FromStatusId
                          join cwfa in _context.CompanyWorkflowActions on cwf.CompanyWorkflowActionId equals cwfa.Id
                          where cwf.ProcessTypeCode == "COMP-VETTING" &&
                                c.Id == cid && !c.IsDeleted.Value &&
                                cwf.IsActive && cwfa.IsActive
                          select cwfa
                         ).ToListAsync();
        }
    }
    public async Task<BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse> ProcessWorkflow(Models.Commands.ProcessCompanyWorkflowCommand cmd, CancellationToken token = default)
    {
        if (cmd.request.EntityReferenceId == null)
        {
            var companyAudit = _context.CompanyAudits.Where(t1 =>
    !_context.CompanyAudits.Any(t2 => t1.Id == t2.Id && t2.VersionId > t1.VersionId) && t1.Id == cmd.request.ContextId).FirstOrDefaultAsync();

            cmd.request.EntityReferenceId = cmd.request.ContextId.ToString();
            cmd.request.EntityCode = CompanyApprovalEntityConstants.Company;
            cmd.request.EntityVersionId = companyAudit?.Result?.VersionId ?? 1;
        }

        var model = System.Text.Json.JsonSerializer.Serialize(cmd.request.Adapt<Models.Requests.ProcessWorkflowItemJson>());
        try
        {

            var result = (cmd.request.EntityCode == null)? (await _context.ProcessWorkflowProcedureResult
                                            .FromSqlInterpolated($"EXEC wrkflw.ProcessCompanyWorkflow @ProcessWorkflowModel={model}")
                                            .ToListAsync(token)).FirstOrDefault() : (await _context.ProcessWorkflowProcedureResult
                                            .FromSqlInterpolated($"EXEC wrkflw.ProcessCompanyEntityWorkflow @ProcessWorkflowModel={model}")
                                            .ToListAsync(token)).FirstOrDefault();

            return result ?? new BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse { ResultId = 0, Code = "ERROR", Description = "No response from stored procedure." };
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<CompanyWorkflow> AddCompanyWorkflow(CompanyWorkflow model)
     => await _companyWorkflowRepository.InsertAsync(model);

    public async Task<bool> UpdateCompanyWorkflow(CompanyWorkflow model)
     => await _companyWorkflowRepository.UpdateAsync(model);

    public async Task<Entities.CompanyWorkflow> GetCompanyWorkflowById(Guid cid)
    {
        return await _context.CompanyWorkflows.AsNoTracking().Where(e => e.Id == cid).FirstOrDefaultAsync();
    }

    public async Task<PageData<CompanyWorkflow>> GetAllCompanyWorkFlows(PaginationModel pagination, GetCompanyWorkflowsFilter filter, CancellationToken token = default)
    {
        Expression<Func<CompanyWorkflow, bool>> query_filter = BuildFilterParams(filter);
        return await this._companyWorkflowRepository.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendCompanyWorkflowIncludes(),
                                pagination.SortBy, token);
    }

    private static Expression<Func<CompanyWorkflow, bool>> BuildFilterParams(GetCompanyWorkflowsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        Expression<Func<CompanyWorkflow, bool>> predicate = e => true;

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.Description));
        }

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

        if (filter.CompanyWorkflowActionId.HasValue && filter.CompanyWorkflowActionId.Value != null)
        {
            predicate = predicate.And(e => e.CompanyWorkflowActionId == filter.CompanyWorkflowActionId.Value);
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

        if (filter.ContextId.HasValue && filter.ContextId.Value != null)
        {
            predicate = predicate.And(e => e.ContextId == filter.ContextId.Value);
        }



        return predicate;
    }
}
