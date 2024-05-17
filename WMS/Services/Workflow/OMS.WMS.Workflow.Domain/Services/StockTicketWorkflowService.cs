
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


public class StockTicketWorkflowService : IStockTicketWorkflowService
{
    private readonly Data.OMSWMSDbContext _context;

    private readonly IRepositoryService<StockTicketWorkflow> _stockTicketWorkflowRepository;
    public StockTicketWorkflowService(Data.OMSWMSDbContext ctxt, IRepositoryService<StockTicketWorkflow> stockTicketWorkflowRepository)
    {
        _context = ctxt;
        _stockTicketWorkflowRepository = stockTicketWorkflowRepository;
    }

    public async Task<StockTicketWorkflow> AddStockTicketWorkflow(StockTicketWorkflow model)
     => await _stockTicketWorkflowRepository.InsertAsync(model);

    public async Task<bool> UpdateStockTicketWorkflow(StockTicketWorkflow model)
     => await _stockTicketWorkflowRepository.UpdateAsync(model);

    public async Task<List<Entities.StockTicketWorkflowAction>> GetWorkflowActions()
    {
        return await _context.StockTicketWorkflowActions.Where(e => e.IsActive).ToListAsync();
    }

    public async Task<List<Entities.StockTicketWorkflow>> GetStockTicketWorkflows()
    {
        return await _context.StockTicketWorkflows
            .Where(e => e.IsActive).ToListAsync();
    }

    public async Task<Entities.StockTicketWorkflow> GetStockTicketWorkflowById(Guid cid)
    {
        return await _context.StockTicketWorkflows.AsNoTracking().Where(e => e.Id == cid).FirstOrDefaultAsync();
    }
    public async Task<List<Entities.StockTicketWorkflowAction>> GetWorkflowActions(Guid stid)
    {
        try
        {
            return await (from stkt in _context.StockTickets
                          join stkwf in _context.StockTicketWorkflows on stkt.StockTicketStatusId equals stkwf.FromStatusId
                          join stkwfa in _context.StockTicketWorkflowActions on stkwf.StockTicketWorkflowActionId equals stkwfa.Id
                          where stkt.Id == stid && !stkt.IsDeleted &&
                                stkwf.NoteTypeId == stkt.StockTicketTypeId &&
                                stkwf.IsActive && stkwfa.IsActive
                          select stkwfa
                         ).Distinct().ToListAsync();
        }
        catch (Exception ex)
        {
            throw;
        }
    }
    public async Task<Entities.StockTicketWorkflow> GetCurrentWorkflowStep(Guid stid, CancellationToken token = default)
    {
        //  fetch specified item instance
        var instance = await _context.StockTickets.SingleAsync(c => c.Id.Equals(stid));
        //  find related workflow step
        return await _context.StockTicketWorkflows
                                .SingleAsync(e =>
                                        e.NoteTypeId == instance.StockTicketTypeId &&
                                        e.ToStatusId == instance.StockTicketStatusId, token);
    }
    public async Task<Entities.StockTicket?> GetStockTicket(Guid id, CancellationToken token = default)
    {
        return await _context.StockTickets
                                .AsNoTracking()
                                .Include(e => e.StockTicketType)
                                .Include(e => e.StockTicketType)
                                .Include(e => e.FromWarehouse).ThenInclude(e => e.WarehouseType)
                                .Include(e => e.ToWarehouse).ThenInclude(e => e.WarehouseType)
                                .SingleAsync(e => e.Id == id);
    }
    public async Task<BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse> ProcessWorkflow(Models.Commands.ProcessStockTicketWorkflowCommand cmd, CancellationToken token = default)
    {
        var model = System.Text.Json.JsonSerializer.Serialize(cmd.request.Adapt<Models.Requests.ProcessWorkflowItemJson>());
        try
        {
            var result = (await _context.ProcessWorkflowProcedureResult
                                            .FromSqlInterpolated($"EXEC wrkflw.ProcessStockTicketWorkflow @ProcessWorkflowModel={model}")
                                            .ToListAsync(token)).FirstOrDefault();

            return result ?? new BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse { ResultId = 0, Code = "ERROR", Description = "No response from stored procedure." };
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<PageData<StockTicketWorkflow>> GetAllStockTicketWorkFlows(PaginationModel pagination, GetStockTicketWorkflowsFilter filter, CancellationToken token = default)
    {
        Expression<Func<StockTicketWorkflow, bool>> query_filter = BuildFilterParams(filter);
        return await this._stockTicketWorkflowRepository.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendStockTicketWorkflowIncludes(),
                                pagination.SortBy, token);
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

        if (filter.IsActive.HasValue && filter.IsActive.Value != null)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrEmpty(filter.ProcessTypeCode))
        {
            predicate = predicate.And(e => e.ProcessTypeCode.Contains(filter.ProcessTypeCode));
        }

        if (!string.IsNullOrEmpty(filter.ProcessTypeCode))
        {
            predicate = predicate.And(e => e.ProcessTypeCode.Contains(filter.ProcessTypeCode));
        }

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.Description));
        }

        if (filter.StockTicketTypeId.HasValue && filter.StockTicketTypeId.Value != null)
        {
            predicate = predicate.And(e => e.NoteTypeId == filter.StockTicketTypeId.Value);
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

        if (filter.RequireApproval.HasValue && filter.RequireApproval.Value != null)
        {
            predicate = predicate.And(e => e.RequireApproval == filter.RequireApproval.Value);
        }

        if (filter.WriteTransaction.HasValue && filter.WriteTransaction.Value != null)
        {
            predicate = predicate.And(e => e.WriteTransaction == filter.WriteTransaction.Value);
        }

        if (filter.CanEdit.HasValue && filter.CanEdit.Value != null)
        {
            predicate = predicate.And(e => e.CanEdit == filter.CanEdit.Value);
        }

        if (filter.TransactEndPoint.HasValue && filter.TransactEndPoint.Value != null)
        {
            predicate = predicate.And(e => e.TransactEndPoint == filter.TransactEndPoint.Value);
        }


        return predicate;
    }
}