
using BuildingBlocks.Domain.Models.Response;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetApprovalEvidenceByIdHandler : MediatR.IRequestHandler<Queries.GetApprovalEvidenceByIdQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.IApprovalService _approvalService;

    public GetApprovalEvidenceByIdHandler(Services.IApprovalService appsvc)
    {
        _approvalService = appsvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Queries.GetApprovalEvidenceByIdQuery query, CancellationToken token)
    {
        //  get stock-ticket being processed & the workflow step (action-id) being executed!
        var result = await _approvalService.GetApprovalEvidenceById(query.request.CurrentUserId, query.request.EvidenceId, token);
        if (result != null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(true, result);

        return OMSResponse.CustomResponse(false);
    }
}
