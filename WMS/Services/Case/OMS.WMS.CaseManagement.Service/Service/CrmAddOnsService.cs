namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class CrmAddOnsService : ICrmAddOnsService
{
    private readonly IMediator _mediator;

    public CrmAddOnsService(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<OMSResponse> GetAllServiceTypesAsync()
    {
        return await _mediator.Send(new GetAllCrmServiceTypesQuery());
    }

    public async Task<OMSResponse> GetAllRequestTypesAsync()
    {
        return await _mediator.Send(new GetAllCrmRequestTypesQuery());
    }

    public async Task<OMSResponse> GetAllCaseCategoriesAsync()
    {
        return await _mediator.Send(new GetAllCrmCaseCategoriesQuery());
    }

    public async Task<OMSResponse> GetAllCaseStatusesAsync()
    {
        return await _mediator.Send(new GetAllCrmCaseStatusesQuery());
    }
}