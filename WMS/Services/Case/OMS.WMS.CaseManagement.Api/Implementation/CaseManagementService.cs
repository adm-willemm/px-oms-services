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

    public async Task<OMSResponse> CreateCaseDetailsAsync(CreateCaseDetailsInputModel model)
    {
        var command = new CreateCaseDetailsCommand(model);
        return await _mediator.Send(command);
    }

    public async Task<OMSResponse> UpdateCaseDetailsAsync(UpdateCaseDetailsInputModel model)
    {
        var command = new UpdateCaseDetailsCommand(model);
        return await _mediator.Send(command);
    }

    public async Task<OMSResponse> CreateCaseAsync(CreateCaseInputModel model)
    {
        var command = new CreateCaseCommand(model);
        var data = await _mediator.Send(command);
        return OMSResponse.CustomResponse(data.IsNotEmpty(), data);
    }
    public async Task<CrmOutputPaginatedData> GetCasesByFilterAsync(GetCaseByFiltersInputModel model)
    {
        var command = new GetCasesFilterCommand(model);
        var data = await _mediator.Send(command);
        return data;
    }
    public async Task<OMSResponse> GetCaseByIdAsync(string caseId)
    {
        var command = new GetCaseByIdCommand(caseId);
        return await _mediator.Send(command);
    }
    public async Task<OMSResponse> UpdateCaseAsync(UpdateCaseInputModel model)
    {
        var command = new UpdateCaseCommand(model);
        return OMSResponse.CustomResponse(await _mediator.Send(command));
    }

    public Task<OMSResponse> ActionCaseStatusAsync(ActionCaseStatusInputModel model)
    {
        throw new NotImplementedException();
    }

    public Task<OMSResponse> DeleteCaseAsync(DeleteCaseInputModel model)
    {
        throw new NotImplementedException();
    }
}