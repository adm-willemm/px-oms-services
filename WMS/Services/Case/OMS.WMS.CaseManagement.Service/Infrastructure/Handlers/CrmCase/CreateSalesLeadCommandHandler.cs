using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class CreateSalesLeadCommandHandler : IRequestHandler<CreateSalesLeadCommand, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;    

    public CreateSalesLeadCommandHandler(ICRMCaseService crmCaseService, ICrmTeamService crmTeamService)
    {
        _crmCaseService = crmCaseService;        
    }

    public async Task<OMSResponse> Handle(CreateSalesLeadCommand command, CancellationToken cancellationToken)
    {
        
        var operation = await _crmCaseService.CreateSalesLead(command.CreateSalesLeadInput);

        if (operation != null)
            return OMSResponse.SuccessResponse(operation);

        return OMSResponse.CustomResponse(false);
    }
}

