
using Entities = BuildingBlocks.Domain.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Data;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;

namespace OMS.WMS.Workflow.Domain.Services;


public class StockTicketWorkflowService : IStockTicketWorkflowService
{
    private readonly Data.OMSWMSDbContext _context;

    private readonly IRepositoryService<StockTicketWorkflow> _stockTicketWorkflowService;
    public StockTicketWorkflowService(Data.OMSWMSDbContext ctxt, IRepositoryService<StockTicketWorkflow> stockTicketWorkflowService)
    {
        _context = ctxt;
        _stockTicketWorkflowService = stockTicketWorkflowService;
    }

    public async Task<StockTicketWorkflow> AddStockTicketWorkflow(StockTicketWorkflow model)
     => await _stockTicketWorkflowService.InsertAsync(model);

    public async Task<bool> UpdateStockTicketWorkflow(StockTicketWorkflow model)
     => await _stockTicketWorkflowService.UpdateAsync(model);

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
}