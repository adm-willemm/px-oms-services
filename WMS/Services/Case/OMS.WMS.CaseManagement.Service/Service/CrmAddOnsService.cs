namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class CrmAddOnsService : ICrmAddOnsService
{
    private readonly IMediator _mediator;

    public CrmAddOnsService(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<OMSResponse> GetAllCaseAreaAsync()
    {
        return await _mediator.Send(new GetCrmCaseAreaQuery());
    }

    public async Task<OMSResponse> GetAllCasePriorityAsync()
    {
        return await _mediator.Send(new GetCrmCasePriorityQuery());
    }

    public async Task<OMSResponse> GetAllCaseProblemTypeAsync()
    {
        return await _mediator.Send(new GetCrmCaseProblemTypeQuery());
    }

    public async Task<OMSResponse> GetAllCaseSolutionTypeAsync()
    {
        return await _mediator.Send(new GetCrmCaseSolutionTypeQuery());
    }

    public async Task<OMSResponse> GetAllCaseSourceAsync()
    {
        return await _mediator.Send(new GetCrmCaseSourceQuery());
    }

    public async Task<OMSResponse> GetAllCaseTypeAsync()
    {
        return await _mediator.Send(new GetCrmCaseTypeQuery()); 
    }
}