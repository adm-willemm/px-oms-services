using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmAddOns;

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

    public async Task<List<CrmRequestTypesOutputModel>> GetAllRequestTypesAsync()
    {
        var command = new GetAllCrmRequestTypesCommand();
        return await _mediator.Send(command);
    }

    public async Task<List<CrmCaseCategoriesOutputModel>> GetAllCaseCategoriesAsync() 
    {
        var command = new GetAllCrmCaseCategoriesCommand(); 
        return await _mediator.Send(command);
    }

    public async Task<List<CrmCaseStatusesOutputModel>> GetAllCaseStatusesAsync()
    {
        var command = new GetAllCrmCaseStatusesCommand(); 
        return await _mediator.Send(command);
    }
}