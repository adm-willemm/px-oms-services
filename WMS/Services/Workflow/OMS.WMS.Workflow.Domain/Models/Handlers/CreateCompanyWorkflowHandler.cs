using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using MediatR;
using OMS.WMS.Workflow.Service.Command.CompanyWorkflow;
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Workflow.Domain.Services;
using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.Workflow.Service.Handler.CompanyWorkflow;

public class CreateCompanyWorkflowHandler : IRequestHandler<CreateCompanyWorkflowCommand, OMSResponse>
{
    private readonly ICompanyWorkflowService _companyWorkflowService;
    public CreateCompanyWorkflowHandler(ICompanyWorkflowService companyWorkflowService)
    {
        _companyWorkflowService = companyWorkflowService;
    }

    public async Task<OMSResponse> Handle(CreateCompanyWorkflowCommand command, CancellationToken cancellationToken)
    {

        command.model.IsActive = true;

        var instance = await _companyWorkflowService.AddCompanyWorkflow(command.model.Adapt<BuildingBlocks.Domain.Entities.CompanyWorkflow>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}