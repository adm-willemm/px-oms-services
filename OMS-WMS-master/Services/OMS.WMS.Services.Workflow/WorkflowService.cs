using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.Data.Services;

namespace OMS.WMS.Services.Workflow;

public class WorkflowService : IWorkflowService
{
    private readonly AutoMapper.IMapper autoMapper;
    private readonly OMSWMSDbContext context;

    public WorkflowService(
                        AutoMapper.IMapper mpr,
                        Data.OMSWMSDbContext ctxt)
    {
        this.context = ctxt;
        this.autoMapper = mpr;
    }

    public async Task<List<Models.Entities.Workflow>> GetAllAsync(CancellationToken token = default)
    {
        return await this.context.Workflows
                                        .Where(m => m.IsActive)
                                        .ToListAsync(token);
    }
    public async Task<Models.Entities.Workflow?> GetAsync(Guid id, CancellationToken token = default)
    {
        return await this.context.Workflows.SingleOrDefaultAsync(m => m.Id == id);
    }
    public async Task<Guid> InsertAsync(Models.Entities.Workflow model, CancellationToken token = default)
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
    public async Task<bool> UpdateAsync(Models.Entities.Workflow model, CancellationToken token = default)
    {
        var instance = await this.context.Workflows.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance != null)
        {
            autoMapper.Map(model, instance);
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
