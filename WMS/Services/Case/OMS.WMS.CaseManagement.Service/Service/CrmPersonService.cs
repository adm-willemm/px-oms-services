using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmPerson;

namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class CrmPersonService : ICrmPersonService
{
    private readonly IMediator _mediator;

    public CrmPersonService(IMediator mediator)
    {
        _mediator = mediator; 
    }

    public async Task<OMSResponse> GetAllCrmPersonsByFilterAsync(GetCrmPersonsByFiltersInputModel model)
    {
        return await _mediator.Send(new GetAllCrmPersonsByFilterQuery(model));
    }

}