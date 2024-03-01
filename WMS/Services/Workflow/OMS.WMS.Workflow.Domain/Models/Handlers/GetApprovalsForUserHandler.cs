
namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetApprovalsForUserHandler : MediatR.IRequestHandler<Queries.GetApprovalsForUserQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.IApprovalService _approvalService;

    public GetApprovalsForUserHandler(Services.IApprovalService appsvc)
    {
        _approvalService = appsvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Queries.GetApprovalsForUserQuery query, CancellationToken cancellationToken)
    {
        //  get stock-ticket being processed & the workflow step (action-id) being executed!
        var result = await _approvalService.GetApprovalsForUser(query.usrid);
        if (result != null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(true, result);

        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(false);
    }
}

