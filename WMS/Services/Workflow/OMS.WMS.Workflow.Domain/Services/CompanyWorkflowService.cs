
using Microsoft.EntityFrameworkCore;

namespace OMS.WMS.Workflow.Domain.Services;

using Entities = BuildingBlocks.Domain.Entities;

public class CompanyWorkflowService : ICompanyWorkflowService
{
    private readonly Data.OMSWMSDbContext _context;
    public CompanyWorkflowService(Data.OMSWMSDbContext ctxt)
    {
        _context = ctxt;
    }

    public async Task<List<Entities.CompanyWorkflowAction>> GetWorkflowActions()
    {
        return await _context.CompanyWorkflowActions.Where(e => e.IsActive).ToListAsync();
    }
    public async Task<List<Entities.CompanyWorkflowAction>> GetWorkflowActions(Guid cid)
    {
        return await (from c in _context.Companies
                      join cwf in _context.CompanyWorkflows on c.CompanyStatusId equals cwf.FromStatusId
                      join cwfa in _context.CompanyWorkflowActions on cwf.CompanyWorkflowActionId equals cwfa.Id
                      where c.Id == cid && !c.IsDeleted &&
                            cwf.IsActive && cwfa.IsActive
                      select cwfa
                     ).ToListAsync();
    }
    public async Task<bool> ProcessWorkflow(Models.Commands.ProcessCompanyWorkflowCommand cmd, CancellationToken token = default)
    {
        using (var transaction = _context.Database.BeginTransaction())
        {
            try
            {
                //  fetch specified item instance
                var instance = await _context.Companies.SingleAsync(c => c.Id == cmd.request.Id);
                //  find related workflow step
                var workflow = await _context.CompanyWorkflows
                                        .SingleAsync(e =>
                                                e.FromStatusId == instance.CompanyStatusId &&
                                                e.CompanyWorkflowActionId == cmd.request.ActionId &&
                                                e.ProcessTypeCode == "COMP-VETTING", token);

                //  check for first status-change entry
                if (!_context.CompanyStatusChanges.Any(e => e.CompanyId == cmd.request.Id))
                {
                    await _context.CompanyStatusChanges.AddAsync(
                                new Entities.CompanyStatusChange
                                {
                                    CompanyId = cmd.request.Id,
                                    CompanyStatusId = instance.CompanyStatusId,
                                    CreatedBy = cmd.request.UserId,
                                }, token);
                }

                //  apply next w/f step
                instance.CompanyStatusId = workflow.ToStatusId;
                instance.Modified = DateTime.Now;
                instance.ModifiedBy = cmd.request.UserId;

                //  create status-change entry
                await _context.CompanyStatusChanges.AddAsync(
                            new Entities.CompanyStatusChange
                            {
                                CompanyId = cmd.request.Id,
                                CompanyStatusId = workflow.ToStatusId,
                                CreatedBy = cmd.request.UserId,
                            }, token);

                return await _context.SaveChangesAsync(token) > 0;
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
