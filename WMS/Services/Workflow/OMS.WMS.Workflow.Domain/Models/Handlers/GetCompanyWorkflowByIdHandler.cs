
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Workflow.Domain.Services;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetCompanyWorkflowByIdHandler : MediatR.IRequestHandler<Queries.GetCompanyWorkflowByIdQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly ICompanyWorkflowService _companyWorkflowService;

    public GetCompanyWorkflowByIdHandler(ICompanyWorkflowService companyWorkflowService)
    {
        _companyWorkflowService = companyWorkflowService;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Queries.GetCompanyWorkflowByIdQuery query, CancellationToken token)
    {
        var companyWorkflow = await _companyWorkflowService.GetCompanyWorkflowById(query.Id);
        if (companyWorkflow != null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(true, companyWorkflow);

        return OMSResponse.CustomResponse(false);
    }
}
