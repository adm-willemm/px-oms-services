using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;
using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Implementation;

public sealed class CaseManagementService : ICaseManagementService
{
    private readonly IMediator _mediator;

    public CaseManagementService(IMediator mediator)
    {
        _mediator = mediator;
    }
     
    public async Task<CaseDetailsCreationOutputModel> CreateCaseDetailsAsync(CreateCaseDetailsInputModel model)
    {
        var command = new CreateCaseDetailsCommand(model);  
        return await _mediator.Send(command);
    }
    
    public async Task<BaseApiResponse<Guid>> CreateCaseAsync(CreateCaseInputModel model)
    {
        var command = new CreateCaseCommand(model);
        var data = await _mediator.Send(command);
        return BaseApiResponse<Guid>.CustomResponse(data.IsNotEmpty(), data);
    }
    public async Task<CrmOutputPaginatedData> GetCasesByFilterAsync(GetCaseByFiltersInputModel model)
    {
        var command = new GetCasesFilterCommand(model);
        var data = await _mediator.Send(command);
        return data;
    }
    public async Task<CrmCaseOutputModel> GetCaseByIdAsync(string caseId)
    {
        var command = new GetCaseByIdCommand(caseId);
        var crmCase = await _mediator.Send(command);
        return crmCase;
    }
    public async Task<BaseApiResponse<bool>> UpdateCaseAsync(UpdateCaseInputModel model)
    {
        var command = new UpdateCaseCommand(model);
        return BaseApiResponse<bool>.CustomResponse(await _mediator.Send(command));
    }

    public Task<BaseApiResponse<bool>> ActionCaseStatusAsync(ActionCaseStatusInputModel model)
    {
        throw new NotImplementedException();
    }

    public Task<BaseApiResponse<bool>> DeleteCaseAsync(DeleteCaseInputModel model)
    {
        throw new NotImplementedException();
    }
}