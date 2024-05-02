using Entities = BuildingBlocks.Domain.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Data;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Domain.Models.Response;
using System.Security.Cryptography;

namespace OMS.WMS.Workflow.Domain.Services;


public class WorkflowsTypeService : IWorkflowsTypeService
{
    private readonly Data.OMSWMSDbContext _context;
    public WorkflowsTypeService(Data.OMSWMSDbContext ctxt)
    {
        _context = ctxt;
    }
    public async Task<List<WorkflowResponse>> GetWorkflows()
    {
        var data = await (from type in _context.WorkflowTypes
                          join wf in _context.Workflows on type.Id equals wf.WorkflowTypeId
                          orderby type.SortId
                          select new WorkflowResponse { Id = wf.Id, WorkflowType = type.Description }
                       ).ToListAsync();
        return data;
    }
}