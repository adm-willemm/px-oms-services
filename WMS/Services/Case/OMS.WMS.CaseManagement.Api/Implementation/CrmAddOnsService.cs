using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmAddOns;

namespace OMS.WMS.CaseManagement.Api.Implementation;

public sealed class CrmAddOnsService : ICrmAddOnsService
{
    private readonly IMediator _mediator;

    public CrmAddOnsService(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<OMSResponse> GetAllServiceTypesAsync()
    {
        var command = new GetAllCrmServiceTypesCommand();
        return await _mediator.Send(command);
    }

    public async Task<OMSResponse> GetAllRequestTypesAsync()
    {
        var command = new GetAllCrmRequestTypesCommand();
        return await _mediator.Send(command);
    }

    public async Task<OMSResponse> GetAllCaseCategoriesAsync() 
    {
        var command = new GetAllCrmCaseCategoriesCommand(); 
        return await _mediator.Send(command);
    }

    public async Task<OMSResponse> GetAllCaseStatusesAsync()
    {
        var command = new GetAllCrmCaseStatusesCommand(); 
        return await _mediator.Send(command);
    }
}