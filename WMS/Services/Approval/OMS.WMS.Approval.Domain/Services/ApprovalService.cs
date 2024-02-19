
using BuildingBlocks.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace OMS.WMS.Approval.Domain.Services;

using Entities = BuildingBlocks.Domain.Entities;

/// <summary>
/// data service for creating approval submissions from workflow components
/// </summary>
public class ApprovalService : IApprovalService
{
    private readonly Data.OMSWMSDbContext _context;
    public ApprovalService(Data.OMSWMSDbContext ctxt)
    {
        _context = ctxt;
    }

    ////  submit a stock-ticket for approval
    //public async Task<bool> AutoApproveStockTicket(Guid stid, CancellationToken token = default)
    //{
    //            //  fetch stock-ticket instance & its current workflow position!
    //            var instance = await _context.StockTickets
    //                                            .AsNoTracking()
    //                                            .Include(e => e.StockTicketType)
    //                                            .Include(e => e.StockTicketType)
    //                                            .Include(e => e.FromWarehouse).ThenInclude(e => e.WarehouseType)
    //                                            .Include(e => e.ToWarehouse).ThenInclude(e => e.WarehouseType)
    //                                            .SingleAsync(e => e.Id == stid);
    //            var workflow = await _context.StockTicketWorkflows
    //                                    .SingleOrDefaultAsync(e =>
    //                                        e.ProcessTypeCode == "APPR" &&
    //                                        e.NoteTypeId == instance.StockTicketTypeId &&
    //                                        e.FromStatusId == instance.StockTicketStatusId);
    //    if ((workflow != null) && workflow.RequireApproval)
    //    {
    //        // checked source-wh is of type MOB
    //        if(instance.FromWarehouse.WarehouseType.Code=="MOB")
    //        {
    //            var approveStatus = await _context.StockTicketStatuses.SingleAsync(e => e.Code == "APPR");
    //            instance.StockTicketStatusId = approveStatus.Id;

    //            await _context.StockTicketStatusChanges.AddAsync(
    //                        new Entities.StockTicketStatusChange
    //                        {
    //                            StockTicketId = stid,
    //                            StockTicketStatusId = instance.StockTicketStatusId,
    //                            CreatedBy = cmd.request.UserId,
    //                        }, token);
    //        }
    //        //  modify stock-ticket status to approve
    //    }

    //    return false;
    //}
    //  submit a stock-ticket for approval
    public async Task<bool> SubmitStockTicket(Guid stid, Guid userId, CancellationToken token = default)
    {
        using (var transaction = _context.Database.BeginTransaction())
        {
            try
            {
                //  fetch stock-ticket instance & its current workflow position!
                var instance = await _context.StockTickets
                                                .AsNoTracking()
                                                .Include(e => e.StockTicketType)
                                                .Include(e => e.StockTicketType)
                                                .Include(e => e.FromWarehouse).ThenInclude(e => e.WarehouseType)
                                                .Include(e => e.ToWarehouse).ThenInclude(e => e.WarehouseType)
                                                .SingleAsync(e => e.Id == stid);
                var workflow = await _context.StockTicketWorkflows
                                        .SingleOrDefaultAsync(e =>
                                            e.ProcessTypeCode == "APPR" &&
                                            e.NoteTypeId == instance.StockTicketTypeId &&
                                            e.FromStatusId == instance.StockTicketStatusId);
                if ((workflow != null) && workflow.RequireApproval)
                {
                    //  if stk-tkt source wh is MOB then operator is also manager, auto-approve
                    if(instance.FromWarehouse.WarehouseType.Code == "")
                    {
                        var approveStatus = await _context.StockTicketStatuses.SingleAsync(e => e.Code == "APPR");
                        instance.StockTicketStatusId = approveStatus.Id;

                        await _context.StockTicketStatusChanges.AddAsync(
                                    new Entities.StockTicketStatusChange
                                    {
                                        StockTicketId = stid,
                                        StockTicketStatusId = instance.StockTicketStatusId,
                                        CreatedBy = userId,
                                    }, token);
                    }

                    //  NB! we have a workflow step that requires approval!
                    //  step #1:    collect the configured approval!
                    //  step #2:    create a stockticketapproval-header!
                    //  step #3:    parse configured approval-person, for each person create a stockticket-approval-evidence entry with evidence change tracking!
                    var approval = await (from a in _context.Approvals
                                          join apt in _context.ApprovalTypes on a.ApprovalTypeId equals apt.Id
                                          where a.IsActive && apt.IsActive &&
                                              apt.Code == "STK-TKT"
                                          select a).FirstOrDefaultAsync(token);
                    if (approval != null)
                    {
                        var persons = await _context.ApprovalPeople.Where(e => e.IsActive && e.ApprovalId == approval.Id && e.WarehouseID == instance.FromWarehouseId).ToListAsync(token);
                        if (persons.Count > 0)
                        {
                            //  create a header entry!
                            var header = new BuildingBlocks.Domain.Entities.StockTicketApprovalHeader
                            {
                                ApprovalId = approval.Id,
                                StockTicketId = instance.Id,
                                IsDeleted = false,
                                IsActive = true,
                                Created = DateTimeOffset.Now,
                                CreatedBy = Guid.Empty
                            };

                            //  parse configure approval persons/warehouse
                            persons.ForEach(p =>
                            {
                                //  create an approval-evidence entry for each person
                                var evidence = new BuildingBlocks.Domain.Entities.StockTicketApprovalEvidence
                                {
                                    PersonId = p.Id,
                                    WarehouseId = instance.FromWarehouseId,
                                    ActionRequestUrl = string.Empty,
                                    Note = string.Empty,
                                    ApprovalEvidenceStatusId = 1,
                                    IsDeleted = false,
                                    IsActive = true,
                                    Created = DateTimeOffset.Now,
                                    CreatedBy = Guid.Empty
                                };
                                //  create a change tracking entry
                                evidence.StockTicketApprovalEvidenceChanges.Add(new BuildingBlocks.Domain.Entities.StockTicketApprovalEvidenceChange
                                {
                                    ApprovalEvidenceStatusId = 1,
                                    Note = "Created",
                                    SortId = 1,
                                    IsActive = true,
                                    IsDeleted = false,
                                    Created = DateTimeOffset.Now,
                                    CreatedBy = Guid.Empty
                                });
                                //  collect evidence against the specific header
                                header.StockTicketApprovalEvidences.Add(evidence);
                            });
                            //  collect the approval header
                            _context.StockTicketApprovalHeaders.Add(header);

                            //  action is completed, update instance to new status-id!
                            instance.StockTicketStatusId = workflow.ToStatusId.Value;
                            _context.StockTickets.Update(instance);

                            //  flush changes to database & commit txn
                            await _context.SaveChangesAsync(token);
                            transaction.Commit();
                        }
                    }
                }

                //  no error & no approval configs!
                return true;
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
