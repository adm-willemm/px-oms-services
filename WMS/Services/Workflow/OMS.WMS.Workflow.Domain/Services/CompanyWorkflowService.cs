
using Mapster;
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
                      where cwf.ProcessTypeCode == "COMP-VETTING" &&
                            c.Id == cid && !c.IsDeleted.Value &&
                            cwf.IsActive && cwfa.IsActive
                      select cwfa
                     ).ToListAsync();
    }
    public async Task<BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse> ProcessWorkflow(Models.Commands.ProcessCompanyWorkflowCommand cmd, CancellationToken token = default)
    {
        var model = System.Text.Json.JsonSerializer.Serialize(cmd.request.Adapt<Models.Requests.ProcessWorkflowItemJson>());
        try
        {
            var result = (await _context.ProcessWorkflowProcedureResult
                                            .FromSqlInterpolated($"EXEC wrkflw.ProcessCompanyWorkflow @ProcessWorkflowModel={model}")
                                            .ToListAsync(token)).FirstOrDefault();

            return result ?? new BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse { ResultId = 0, Code = "ERROR", Description = "No response from stored procedure." };
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
