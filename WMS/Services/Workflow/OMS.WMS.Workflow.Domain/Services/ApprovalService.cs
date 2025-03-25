
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System;

namespace OMS.WMS.Workflow.Domain.Services;

public class ApprovalService : IApprovalService
{
    private readonly Data.OMSWMSDbContext _context;
    public ApprovalService(Data.OMSWMSDbContext ctxt)
    {
        _context = ctxt;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.GetApprovalsForUserResponse?> GetApprovalEvidenceById(Guid usrid, Guid aeid, CancellationToken token = default)
    {
        return (await GetApprovals(usrid, aeid, token))?.FirstOrDefault();
    }
    public async Task<List<BuildingBlocks.Domain.Models.Response.GetApprovalsForUserResponse>?> GetApprovalsForUser(Guid usrid, CancellationToken token = default)
    {
        return await GetApprovals(usrid, null, token);
    }
    private async Task<List<BuildingBlocks.Domain.Models.Response.GetApprovalsForUserResponse>?> GetApprovals(Guid usrid, Guid? aeid, CancellationToken token = default)
    {
        try
        {
            return await _context.GetApprovalsForUserResponse
                                            .FromSqlInterpolated($"EXEC wrkflw.GetApprovalsForUser @ids_usr_sub={usrid}, @EvidenceId={aeid}")
                                            .ToListAsync(token);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<BuildingBlocks.Domain.Models.Response.GetApprovalsForUserResponse?> ProcessApproval(Models.Requests.ProcessApprovalRequest req, CancellationToken token = default)
    {
        var model = System.Text.Json.JsonSerializer.Serialize(req.Adapt<Models.Requests.ProcessApprovalRequestJson>());
        try
        {
            return (await _context.GetApprovalsForUserResponse
                                            .FromSqlInterpolated($"EXEC wrkflw.ProcessApproval @ProcessApprovalModel={model}")
                                            .ToListAsync(token)).FirstOrDefault();
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
