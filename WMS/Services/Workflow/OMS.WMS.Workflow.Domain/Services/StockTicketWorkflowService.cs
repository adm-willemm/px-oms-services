using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.EntityFrameworkCore;

namespace OMS.WMS.Workflow.Domain.Services;

using Entities = BuildingBlocks.Domain.Entities;

public class StockTicketWorkflowService : IStockTicketWorkflowService
{
    private readonly Data.OMSWMSDbContext _context;
    public StockTicketWorkflowService(Data.OMSWMSDbContext ctxt)
    {
        _context = ctxt;
    }

    public async Task<List<Entities.StockTicketWorkflowAction>> GetWorkflowActions()
    {
        return await _context.StockTicketWorkflowActions.Where(e => e.IsActive).ToListAsync();
    }
    public async Task<List<Entities.StockTicketWorkflowAction>> GetWorkflowActions(Guid stid)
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
    public async Task<Entities.StockTicketWorkflow?> GetCurrentWorkflowActionForStockTicket(Guid id, int actid, CancellationToken token = default)
    {
        return await (from stkt in _context.StockTickets
                                                .AsNoTracking()
                                                .Include(e => e.StockTicketType)
                                                .Include(e => e.StockTicketType)
                                                .Include(e => e.FromWarehouse).ThenInclude(e => e.WarehouseType)
                                                .Include(e => e.ToWarehouse).ThenInclude(e => e.WarehouseType)
                      join stkwf in _context.StockTicketWorkflows
                                                .AsNoTracking()
                                                .Include(e => e.StockTicketWorkflowAction)
                                on new { TypeId = (int?)stkt.StockTicketTypeId, StatusId = (int?)stkt.StockTicketStatusId } equals new { TypeId = stkwf.NoteTypeId, StatusId = stkwf.FromStatusId }
                        where stkt.Id == id && !stkt.IsDeleted && stkwf.StockTicketWorkflowActionId == actid
                        select stkwf).SingleOrDefaultAsync(token);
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
    public async Task<(bool success, bool approvalRequired)> TryProcessWorkflow(Models.Commands.ProcessStockTicketWorkflowCommand cmd, CancellationToken token = default)
    {
        throw new NotImplementedException();

        //using (var transaction = _context.Database.BeginTransaction())
        //{
        //    try
        //    {
        //        //  fetch specified item instance
        //        var instance = await _context.StockTickets.SingleAsync(e => e.Id == cmd.request.Id);
        //        //  find related workflow step
        //        var workflow = await _context.StockTicketWorkflows
        //                                .SingleAsync(e =>
        //                                        e.FromStatusId == instance.StockTicketStatusId &&
        //                                        e.NoteTypeId == instance.StockTicketTypeId &&
        //                                        e.StockTicketWorkflowActionId == cmd.request.ActionId, token);

        //        //  check for first status-change entry
        //        if (!_context.StockTicketStatusChanges.Any(e => e.StockTicketId == cmd.request.Id))
        //        {
        //            await _context.StockTicketStatusChanges.AddAsync(
        //                        new Entities.StockTicketStatusChange
        //                        {
        //                            StockTicketId = cmd.request.Id,
        //                            StockTicketStatusId = instance.StockTicketStatusId,
        //                            CreatedBy = cmd.request.UserId,
        //                        }, token);
        //        }

        //        //  apply next w/f step
        //        instance.StockTicketStatusId = workflow.ToStatusId.Value;
        //        instance.Modified = DateTime.Now;
        //        instance.ModifiedBy = cmd.request.UserId;

        //        //  create status-change entry
        //        await _context.StockTicketStatusChanges.AddAsync(
        //                    new Entities.StockTicketStatusChange
        //                    {
        //                        StockTicketId = cmd.request.Id,
        //                        StockTicketStatusId = workflow.ToStatusId.Value,
        //                        CreatedBy = cmd.request.UserId,
        //                    }, token);

        //        var result = await _context.SaveChangesAsync(token) > 0;

        //        return (result, workflow.RequireApproval);
        //    }
        //    catch (Exception)
        //    {
        //        // Rollback the transaction in case of an exception
        //        transaction.Rollback();
        //        throw;
        //    }
        //}
    }
}