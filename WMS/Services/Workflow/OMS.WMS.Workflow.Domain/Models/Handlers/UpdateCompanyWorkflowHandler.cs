using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Workflow.Domain.Services;
using OMS.WMS.Workflow.Service.Command.CompanyWorkflow;

namespace OMS.WMS.Workflow.Service.Handler.CompanyWorkflow;

public class UpdateCompanyWorkflowHandler : IRequestHandler<UpdateCompanyWorkflowCommand, OMSResponse>
{
    private readonly ICompanyWorkflowService _companyWorkflowService;
    public UpdateCompanyWorkflowHandler(ICompanyWorkflowService companyWorkflowService)
    {
        _companyWorkflowService = companyWorkflowService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyWorkflowCommand command, CancellationToken cancellationToken)
    {
        var CompanyWorkflow = await _companyWorkflowService.GetCompanyWorkflowById(command.model.Id);
        if (CompanyWorkflow == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Company Workflow!");

        command.model.Created = CompanyWorkflow.Created;
        command.model.CreatedBy = CompanyWorkflow.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _companyWorkflowService.UpdateCompanyWorkflow(command.model.Adapt<BuildingBlocks.Domain.Entities.CompanyWorkflow>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}