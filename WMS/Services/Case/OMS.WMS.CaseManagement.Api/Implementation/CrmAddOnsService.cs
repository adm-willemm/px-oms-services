using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Interface;
using OMS.WMS.CaseManagement.Api.Responses;

namespace OMS.WMS.CaseManagement.Api.Implementation;

public sealed class CrmAddOnsService : ICrmAddOnsService
{
    private readonly IMediator _mediator;

    public CrmAddOnsService(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<List<CrmServiceTypesOutputModel>> GetAllServiceTypesAsync()
    {
        var command = new GetAllCrmServiceTypesCommand();
        return await _mediator.Send(command);
    }
}