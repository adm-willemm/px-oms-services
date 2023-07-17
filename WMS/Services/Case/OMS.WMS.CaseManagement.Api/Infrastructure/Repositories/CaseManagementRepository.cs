using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

public class CaseManagementRepository : ICaseManagementRepository
{
    private readonly WMS.Data.OMSWMSDbContext context;

    public CaseManagementRepository(
                        WMS.Data.OMSWMSDbContext ctxt)
    {
        context = ctxt;
    }

    public async Task<List<CRMCaseStatus>> GetCRMCaseStatuses(CancellationToken token = default)
    {
        try
        {
            return await context.GetAllAsync<CRMCaseStatus>(m => m.IsActive, token);
        }
        catch (Exception ex)
        {

            throw ex;
        }
    }

    public async Task<List<CRMCase>> GetAllAsync(CancellationToken token = default)
    {
        return await context.CRMCases
                                        .Where(m => m.IsActive)
                                        .ToListAsync(token);
    }

    public async Task<PagedList<CRMCase>> GetCRMCaseByFiltersAsync(GetCaseByFiltersInputModel filterRequest)
    {
        var cases = context.CRMCases.OrderBy(u => u.Id).AsQueryable();

        return await PagedList<CRMCase>.CreateAsync(cases,
            filterRequest.PageNumber, filterRequest.PageSize);
    }

    public async Task<CRMCase?> GetAsync(Guid id, CancellationToken token = default)
    {
        return await context.CRMCases.SingleOrDefaultAsync(m => m.Id == id);
    }
    public async Task<Guid> InsertAsync(CRMCase model, CancellationToken token = default)
    {
        var instance = await context.CRMCases.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance == null)
        {
            context.CRMCases.Add(model);
            await context.SaveChangesAsync();

            return model.Id;
        }

        throw new InvalidDataException("An existing record match was found, insert failed!");
    }
    public async Task<bool> UpdateAsync(CRMCase model, CancellationToken token = default)
    {
        var instance = await context.CRMCases.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance != null)
        {
            model.Adapt(instance);
            return await context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, update failed!");
    }
    public async Task<bool> DeleteAsync(Guid id, CancellationToken token = default)
    {
        var instance = await context.CRMCases.SingleOrDefaultAsync(m => m.Id == id);
        if (instance != null)
        {
            context.CRMCases.Remove(instance);

            return await context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, delete failed!");
    }

    public async Task<bool> Action(Guid id, int newStatusId)
    {
        var instance = await context.CRMCases.FindAsync(id);
        if (instance == null)
        {
            throw new InvalidDataException("The specified Job Card Id returns no data!");
        }

        //  add new status change record for historical tracking
        instance.CRMCaseStatusChanges.Add(new CRMCaseStatusChange
        {
            CRMCaseId = instance.Id,
            CRMCaseStatusId = instance.CurrentStatusId,
            CreatedBy = Guid.Empty,
            Created = DateTime.Now
        });
        instance.CurrentStatusId = newStatusId;

        var results = await context.SaveChangesAsync();

        return results >= 1;
    }
    public Task<bool> Action(Guid id, CRMCaseStatus newStatus)
    {
        throw new NotImplementedException();
    }
}
