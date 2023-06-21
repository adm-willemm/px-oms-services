
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Models;
using System.Linq.Expressions;

namespace OMS.WMS.Domain.CaseManagement.Data.Repositories;

public class CaseManagementRepository : ICaseManagementRepository
{
    private readonly AutoMapper.IMapper autoMapper;
    private readonly WMS.Data.OMSWMSDbContext context;

    public CaseManagementRepository(
                        IMapper mpr,
                        WMS.Data.OMSWMSDbContext ctxt)
    {
        this.autoMapper = mpr;
        context = ctxt;
    }

    public async Task<List<Models.Entities.CRMCaseStatus>> GetCRMCaseStatuses(CancellationToken token = default)
    {
        return await this.context.GetAllAsync<Models.Entities.CRMCaseStatus>(m => m.IsActive, token);
    }
    public async Task<List<Models.Entities.CRMCaseType>> GetCRMCaseTypes(CancellationToken token = default)
    {
        return await this.context.GetAllAsync<Models.Entities.CRMCaseType>(m => m.IsActive, token);
    }

    public async Task<List<Models.Entities.CRMCase>> GetAllAsync(CancellationToken token = default)
    {
        return await this.context.CRMCases
                                        .Where(m => m.IsActive)
                                        .ToListAsync(token);
    }
    public async Task<Models.Entities.CRMCase?> GetAsync(Guid id, CancellationToken token = default)
    {
        return await this.context.CRMCases.SingleOrDefaultAsync(m => m.Id == id);
    }
    public async Task<Guid> InsertAsync(Models.Entities.CRMCase model, CancellationToken token = default)
    {
        var instance = await this.context.CRMCases.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance == null)
        {
            this.context.CRMCases.Add(model);
            await this.context.SaveChangesAsync();

            return model.Id;
        }

        throw new InvalidDataException("An existing record match was found, insert failed!");
    }
    public async Task<bool> UpdateAsync(Models.Entities.CRMCase model, CancellationToken token = default)
    {
        var instance = await this.context.CRMCases.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance != null)
        {
            autoMapper.Map(model, instance);
            return await this.context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, update failed!");
    }
    public async Task<bool> DeleteAsync(Guid id, CancellationToken token = default)
    {
        var instance = await this.context.CRMCases.SingleOrDefaultAsync(m => m.Id == id);
        if (instance != null)
        {
            this.context.CRMCases.Remove(instance);

            return await this.context.SaveChangesAsync() > 0;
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
        instance.CRMCaseStatusChanges.Add(new Models.Entities.CRMCaseStatusChange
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
    public Task<bool> Action(Guid id, Models.Entities.CRMCaseStatus newStatus)
    {
        throw new NotImplementedException();
    }
}
