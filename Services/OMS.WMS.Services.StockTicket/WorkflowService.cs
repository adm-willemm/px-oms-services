using BuildingBlocks.Domain.Entities.StockTicketEntities.Workflow;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Services.StockTicketService;

public class WorkflowService : IWorkflowService
{
    private readonly OMSWMSDbContext context;

    public WorkflowService(
                        Data.OMSWMSDbContext ctxt)
    {
        this.context = ctxt;
    }

    public async Task<List<Workflow>> GetAllAsync(CancellationToken token = default)
    {
        return await this.context.Workflows
                                        .Where(m => m.IsActive)
                                        .ToListAsync(token);
    }
    public async Task<Workflow?> GetAsync(Guid id, CancellationToken token = default)
    {
        return await this.context.Workflows.SingleOrDefaultAsync(m => m.Id == id);
    }
    public async Task<Guid> InsertAsync(Workflow model, CancellationToken token = default)
    {
        var instance = await this.context.Workflows.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance == null)
        {
            this.context.Workflows.Add(model);
            await this.context.SaveChangesAsync();

            return model.Id;
        }

        throw new InvalidDataException("An existing record match was found, insert failed!");
    }
    public async Task<bool> UpdateAsync(Workflow model, CancellationToken token = default)
    {
        var instance = await this.context.Workflows.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance != null)
        {
            model.Adapt(instance);
            return await this.context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, update failed!");
    }
    public async Task<bool> DeleteAsync(Guid id, CancellationToken token = default)
    {
        var instance = await this.context.Workflows.SingleOrDefaultAsync(m => m.Id == id);
        if (instance != null)
        {
            this.context.Workflows.Remove(instance);

            return await this.context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, delete failed!");
    }
}
