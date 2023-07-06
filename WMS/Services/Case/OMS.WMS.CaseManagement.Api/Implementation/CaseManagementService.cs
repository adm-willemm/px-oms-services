using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Interface;
using OMS.WMS.CaseManagement.Api.Request;
using OMS.WMS.CaseManagement.Api.Requests.FilterRequests;

namespace OMS.WMS.CaseManagement.Api.Implementation;

public sealed class CaseManagementService : ICaseManagementService
{
    private readonly IMediator _mediator;

    public CaseManagementService(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<Guid> CreateCaseAsync(CreateCaseInputModel model) 
    {
        var command = new CreateCaseCommand(model);  
        return await _mediator.Send(command);
    }
    public async Task<PagedList<CRMCase>> GetCasesByFilterAsync(CaseFilterRequest model)
    { 
        var command = new GetCasesFilterCommand(model); 
        return await _mediator.Send(command); 
    }
    public async Task<CRMCase> GetCaseByIdAsync(string caseId)   
    {
        var command = new GetCaseByIdCommand(caseId);
        return await _mediator.Send(command);
    }
    public async Task<bool> UpdateCaseAsync(UpdateCaseInputModel model)
    {
        var command = new UpdateCaseCommand(model);
        return await _mediator.Send(command); 
    }
    public async Task<bool> DeleteCaseAsync(DeleteCaseInputModel model)
    {
        var command = new DeleteCaseCommand(model);
        return await _mediator.Send(command);
    }
    public async Task<bool> ActionCaseStatusAsync(ActionCaseStatusInputModel model)
    {
        var command = new ActionCaseStatusCommand(model);
        return await _mediator.Send(command);
    }
}