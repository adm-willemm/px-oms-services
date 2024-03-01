
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class ProcessApprovalHandler : MediatR.IRequestHandler<Commands.ProcessApprovalCommand, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.IApprovalService _approvalService;

    public ProcessApprovalHandler(Services.IApprovalService appsvc)
    {
        _approvalService = appsvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Commands.ProcessApprovalCommand cmd, CancellationToken cancellationToken)
    {
        //  get stock-ticket being processed & the workflow step (action-id) being executed!
        var result = await _approvalService.ProcessApproval(cmd.request);
        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(true, result);
    }
}
