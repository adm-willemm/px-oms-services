using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Workflow.Service.Core.Implementation;

using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using System.Linq.Expressions;
using MongoDB.Driver.Core.Operations;
using System.Threading;
using System.Collections.Generic;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Domain.Enums;
using OMS.WMS.Workflow.Service.Core.Interfaces;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.Workflow.Data.Models.Responses.StockTickes;

public class WorkflowService : IWorkflowService
{
    private readonly OMSWMSDbContext _context;
    private readonly IRepositoryService<Workflow> _workflowService;
    private readonly IRepositoryService<WorkflowType> _workflowTypeService;
    private readonly IRepositoryService<StockTicketWorkflowAction> _stockTicketWorkflowActionService;
    private readonly IRepositoryService<StockTicketWorkflow> _stockTicketWorkflowService;
    private readonly IRepositoryService<CRMCaseWorkflow> _crmCaseWorkflowService;
    private readonly IRepositoryService<StockTicket> _stockTicketService;

    public WorkflowService(
            OMSWMSDbContext context,
            IRepositoryService<Workflow> workflowService,
            IRepositoryService<WorkflowType> workflowTypeService,
            IRepositoryService<StockTicketWorkflowAction> stockTicketWorkflowActionService,
            IRepositoryService<StockTicketWorkflow> stockTicketWorkflowService,
            IRepositoryService<CRMCaseWorkflow> crmCaseWorkflowService,
            IRepositoryService<StockTicket> stockTicketService)
    {
        _context = context;
        _workflowService = workflowService;
        _workflowTypeService = workflowTypeService;
        _stockTicketWorkflowActionService = stockTicketWorkflowActionService;
        _stockTicketWorkflowService = stockTicketWorkflowService;
        _crmCaseWorkflowService = crmCaseWorkflowService;
        _stockTicketService = stockTicketService;
    }

    public async Task<WorkflowType> GetWorkflowTypeById(int id)
   => await _workflowTypeService.GetByKeyAsync(filter: e => e.Id == id);

    public async Task<IEnumerable<WorkflowType>> GetWorkflowTypes()
     => await _workflowTypeService.GetAsync(filter: e => e.IsActive);

    public async Task<IEnumerable<Workflow>> GetWorkflowsByWorkflowTypeId(int id)
     => await _workflowService.GetAsync(filter: e => e.IsActive && e.WorkflowTypeId == id);
    public async Task<Workflow> GetWorkflowById(Guid id)
    => await _workflowService.GetByKeyAsync(filter: e => e.Id == id);

    public async Task<IEnumerable<StockTicketWorkflow>> GetStockTicketWorkflowsByWorkflowId(Guid id)
   => await _stockTicketWorkflowService.GetAsync(filter: e => e.IsActive && e.WorkflowId == id);

    public async Task<IEnumerable<StockTicketWorkflow>> GetStockTicketWorkflowsByProcessTypeCodeAndFromStatusId(string processTypeCode, int fromStatusId)
     => await _stockTicketWorkflowService.GetAsync(filter: e => e.IsActive && e.ProcessTypeCode == processTypeCode && e.FromStatusId == fromStatusId, query => query.ExtendStockTicketWorkflowIncludes());

    public async Task<IEnumerable<StockTicketWorkflow>> GetStockTicketWorkflows(GetStockTicketWorkflowsFilter filter, CancellationToken token = default)
    {
        Expression<Func<StockTicketWorkflow, bool>> query_filter = BuildFilterParams(filter);
        return await _stockTicketWorkflowService.GetAsync(
                                query_filter,
                                query => query.ExtendStockTicketWorkflowIncludes());
    }

    public async Task<IEnumerable<StockTicketWorkflowAction>> GetStockTicketWorkflowActions()
    => await _stockTicketWorkflowActionService.GetAsync(filter: e => e.IsActive);

    public async Task<IEnumerable<CRMCaseWorkflow>> GetCRMCaseWorkflowsByWorkflowId(Guid id)
    => await _crmCaseWorkflowService.GetAsync(filter: e => e.IsActive && e.WorkflowId == id);

    public async Task<IEnumerable<CRMCaseWorkflow>> GetCRMCaseWorkflowsByStepNameAndFromStatusId(string stepName, int fromStatusId)
    => await _crmCaseWorkflowService.GetAsync(filter: e => e.IsActive && e.StepName == stepName && e.FromStatusId == fromStatusId, query => query.ExtendCRMCaseWorkflowIncludes());

    public async Task<IEnumerable<CRMCaseWorkflow>> GetCRMCaseWorkflows(GetCRMCaseWorkflowsFilter filter, CancellationToken token = default)
    {
        Expression<Func<CRMCaseWorkflow, bool>> query_filter = BuildFilterParams(filter);
        return await _crmCaseWorkflowService.GetAsync(
                                query_filter,
                                query => query.ExtendCRMCaseWorkflowIncludes());
    }

    private static Expression<Func<StockTicketWorkflow, bool>> BuildFilterParams(GetStockTicketWorkflowsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;


        Expression<Func<StockTicketWorkflow, bool>> predicate = e => true;

        if (filter.WorkflowId.HasValue && filter.WorkflowId.Value != null)
        {
            predicate = predicate.And(e => e.WorkflowId == filter.WorkflowId.Value);
        }

        if (filter.WarehouseTypeId.HasValue && filter.WarehouseTypeId.Value != null)
        {
            predicate = predicate.And(e => e.WarehouseTypeID == filter.WarehouseTypeId.Value);
        }

        if (filter.StockTicketWorkflowActionId.HasValue && filter.StockTicketWorkflowActionId.Value != null)
        {
            predicate = predicate.And(e => e.StockTicketWorkflowActionId == filter.StockTicketWorkflowActionId.Value);
        }

        if (filter.StockTicketWorkflowActionId.HasValue && filter.StockTicketWorkflowActionId.Value != null)
        {
            predicate = predicate.And(e => e.StockTicketWorkflowActionId == filter.StockTicketWorkflowActionId.Value);
        }

        if (filter.FromStatusId.HasValue && filter.FromStatusId.Value != null)
        {
            predicate = predicate.And(e => e.FromStatusId == filter.FromStatusId.Value);
        }

        if (filter.ToStatusId.HasValue && filter.ToStatusId.Value != null)
        {
            predicate = predicate.And(e => e.ToStatusId == filter.ToStatusId.Value);
        }

        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                e.Description.Contains(filter.TryMatch));
        }

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.Description));
        }

        if (!string.IsNullOrEmpty(filter.ProcessTypeCode))
        {
            predicate = predicate.And(e => e.ProcessTypeCode.Contains(filter.ProcessTypeCode));
        }

        if (!string.IsNullOrEmpty(filter.TypicalRoleType))
        {
            predicate = predicate.And(e => e.TypicalRoleType.Contains(filter.TypicalRoleType));
        }

        if (!string.IsNullOrEmpty(filter.ExtendedActionTypeHandler))
        {
            predicate = predicate.And(e => e.ExtendedActionTypeHandler.Contains(filter.ExtendedActionTypeHandler));
        }

        return predicate;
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

        if (filter.CompanyId.HasValue && filter.CompanyId.Value != null)
        {
            predicate = predicate.And(e => e.CompanyId == filter.CompanyId.Value);
        }

        if (filter.CRMRequestTypeId.HasValue && filter.CRMRequestTypeId.Value != null)
        {
            predicate = predicate.And(e => e.CRMRequestTypeId == filter.CRMRequestTypeId.Value);
        }

        if (filter.FromStatusId.HasValue && filter.FromStatusId.Value != null)
        {
            predicate = predicate.And(e => e.FromStatusId == filter.FromStatusId.Value);
        }

        if (filter.ToStatusId.HasValue && filter.ToStatusId.Value != null)
        {
            predicate = predicate.And(e => e.ToStatusId == filter.ToStatusId.Value);
        }

        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                e.StepName.Contains(filter.TryMatch));
        }

        if (!string.IsNullOrEmpty(filter.StepName))
        {
            predicate = predicate.And(e => e.StepName.Contains(filter.StepName));
        }

        return predicate;
    }

    public async Task<StockTicketStatusChange> AddStockTicketStatusChangeAsync(StockTicketStatusChange statusChange)
    {
        var result = await _context.StockTicketStatusChanges.AddAsync(statusChange);
        return result.Entity;
    }

    public async Task<CRMCaseStatusChange> AddCaseStatusChangeAsync(CRMCaseStatusChange statusChange)
    {
        var result = await _context.CRMCaseStatusChanges.AddAsync(statusChange);
        return result.Entity;
    }

    public async Task<ApprovalEvidenceStatusChange> AddApprovalEvidenceStatusChangeAsync(ApprovalEvidenceStatusChange statusChange)
    {
        var result = await _context.ApprovalEvidenceStatusChanges.AddAsync(statusChange);
        return result.Entity;
    }

    public async Task<JobCardStatusChange> AddJobCardStatusChangeAsync(JobCardStatusChange statusChange)
    {
        var result = await _context.JobCardStatusChanges.AddAsync(statusChange);
        return result.Entity;
    }
    public async Task<IEnumerable<ActionResponse>> GetStockTicketWorkflowActions(Guid stockTicketId)
    {
        var stockTicket = await _stockTicketService.GetByKeyAsync(a => a.Id == stockTicketId);
        if (stockTicket != null)
        {
            var query = from m in _context.StockTicketWorkflows.Include("StockTicketWorkflowAction")
                        where m.IsActive == true && m.NoteTypeId == stockTicket.StockTicketTypeId
                        && m.FromStatusId == stockTicket.StockTicketStatusId
                        select new ActionResponse
                        {
                            Id = m.StockTicketWorkflowAction.Id,
                            Description = m.StockTicketWorkflowAction.Description
                        };

           return await query.ToListAsync();
        }

        return new List<ActionResponse>();
    }

}