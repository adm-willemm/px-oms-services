using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Interface;
using OMS.WMS.CaseManagement.Api.Request;
using OMS.WMS.CaseManagement.Api.Requests.FilterRequests;
using OMS.WMS.CaseManagement.Api.Responses;

namespace OMS.WMS.CaseManagement.Api.Implementation;

public sealed class CaseManagementService : ICaseManagementService
{
    private readonly IMediator _mediator;

    public CaseManagementService(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<BaseApiResponse<Guid>> CreateCaseAsync(CreateCaseInputModel model) 
    {
        var command = new CreateCaseCommand(model);  
        var data = await _mediator.Send(command);
        return BaseApiResponse<Guid>.CustomResponse(data.IsNotEmpty(), data);
    }
    public async Task<BaseApiResponse<PagedList<CRMCase>>> GetCasesByFilterAsync(CaseFilterRequest model)
    { 
        var command = new GetCasesFilterCommand(model); 
        var data = await _mediator.Send(command);
        return BaseApiResponse<PagedList<CRMCase>>.CustomExistsResponse(data.IsNotNullOrEmpty(), data);
    }
    public async Task<BaseApiResponse<CrmCaseOutputModel>> GetCaseByIdAsync(string caseId)   
    {
        var command = new GetCaseByIdCommand(caseId);
        var crmCase = await _mediator.Send(command);
        var data = crmCase?.Adapt<CrmCaseOutputModel>();
        return BaseApiResponse<CrmCaseOutputModel>.CustomExistsResponse(data.IsNotNull(), data);
    }
    public async Task<BaseApiResponse<bool>> UpdateCaseAsync(UpdateCaseInputModel model)
    {
        var command = new UpdateCaseCommand(model);
        return BaseApiResponse<bool>.CustomResponse(await _mediator.Send(command));
    }
    public async Task<BaseApiResponse<bool>> DeleteCaseAsync(DeleteCaseInputModel model)
    {
        var command = new DeleteCaseCommand(model);
        return BaseApiResponse<bool>.CustomResponse(await _mediator.Send(command));
    }
    public async Task<BaseApiResponse<bool>> ActionCaseStatusAsync(ActionCaseStatusInputModel model)
    {
        var command = new ActionCaseStatusCommand(model);
        return BaseApiResponse<bool>.CustomResponse(await _mediator.Send(command));
    }

}