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

    public async Task<OMSResponse> GetAllRequestTypesAsync(int? serviceTypeId) 
    {
        return await _mediator.Send(new GetAllCrmRequestTypesQuery(serviceTypeId));
    }

    public async Task<OMSResponse> GetAllCaseCategoriesAsync(int? requestTypeId)
    {
        return await _mediator.Send(new GetAllCrmCaseCategoriesQuery(requestTypeId));
    }

    public async Task<OMSResponse> GetAllCaseStatusesAsync()
    {
        return await _mediator.Send(new GetAllCrmCaseStatusesQuery());
    }

    public async Task<OMSResponse> GetAllServiceCaseTypesAsync()
    {
        return await _mediator.Send(new GetAllCrmServiceCaseTypesQuery()); 
    }

    public async Task<OMSResponse> GetAllServiceCaseItemsAsync(int? caseCategoryId)
    {
        return await _mediator.Send(new GetAllCrmServiceCaseItemsQuery(caseCategoryId)); 
    }
}