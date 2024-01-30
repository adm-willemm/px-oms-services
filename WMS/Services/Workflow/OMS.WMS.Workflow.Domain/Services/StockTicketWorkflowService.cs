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
    public async Task<List<Entities.StockTicketWorkflowAction>> GetWorkflowActions(Guid cid)
    {
        return await (from c in _context.StockTickets
                      join cwf in _context.StockTicketWorkflows on c.StockTicketStatusId equals cwf.FromStatusId
                      join cwfa in _context.StockTicketWorkflowActions on cwf.StockTicketWorkflowActionId equals cwfa.Id
                      where c.Id == cid && !c.IsDeleted &&
                            cwf.NoteTypeId == c.StockTicketTypeId &&
                            cwf.IsActive && cwfa.IsActive
                      select cwfa
                     ).Distinct().ToListAsync();
    }
    public async Task<(bool success, bool approvalRequired)> TryProcessWorkflow(Models.Commands.ProcessStockTicketWorkflowCommand cmd, CancellationToken token = default)
    {
        using (var transaction = _context.Database.BeginTransaction())
        {
            try
            {
                //  fetch specified item instance
                var instance = await _context.StockTickets.SingleAsync(c => c.Id == cmd.request.Id);
                //  find related workflow step
                var workflow = await _context.StockTicketWorkflows
                                        .SingleAsync(e =>
                                                e.FromStatusId == instance.StockTicketStatusId &&
                                                e.NoteTypeId == instance.StockTicketTypeId &&
                                                e.StockTicketWorkflowActionId == cmd.request.ActionId, token);

                //  check for first status-change entry
                if (!_context.StockTicketStatusChanges.Any(e => e.StockTicketId == cmd.request.Id))
                {
                    await _context.StockTicketStatusChanges.AddAsync(
                                new Entities.StockTicketStatusChange
                                {
                                    StockTicketId = cmd.request.Id,
                                    StockTicketStatusId = instance.StockTicketStatusId,
                                    CreatedBy = cmd.request.UserId,
                                }, token);
                }

                //  apply next w/f step
                instance.StockTicketStatusId = workflow.ToStatusId.Value;
                instance.Modified = DateTime.Now;
                instance.ModifiedBy = cmd.request.UserId;

                //  create status-change entry
                await _context.StockTicketStatusChanges.AddAsync(
                            new Entities.StockTicketStatusChange
                            {
                                StockTicketId = cmd.request.Id,
                                StockTicketStatusId = workflow.ToStatusId.Value,
                                CreatedBy = cmd.request.UserId,
                            }, token);

                var result = await _context.SaveChangesAsync(token) > 0;

                return (result, workflow.RequireApproval);
            }
            catch (Exception)
            {
                // Rollback the transaction in case of an exception
                transaction.Rollback();
                throw;
            }
        }
    }
}