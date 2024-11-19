
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Workflow.Domain.Services;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetCRMCaseWorkflowByIdHandler : MediatR.IRequestHandler<Queries.GetCRMCaseWorkflowByIdQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly ICRMCaseWorkflowService _crmCaseWorkflowService;

    public GetCRMCaseWorkflowByIdHandler(ICRMCaseWorkflowService crmCaseWorkflowService)
    {
        _crmCaseWorkflowService = crmCaseWorkflowService;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Queries.GetCRMCaseWorkflowByIdQuery query, CancellationToken token)
    {
        var CRMCaseWorkflow = await _crmCaseWorkflowService.GetCRMCaseWorkflowById(query.Id);
        if (CRMCaseWorkflow != null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(true, CRMCaseWorkflow);

        return OMSResponse.CustomResponse(false);
    }
}
