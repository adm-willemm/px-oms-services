using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Enums;
using Mapster;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class ActionCaseCommandHandler : IActionCaseCommandHandler
{
    private readonly ICaseManagementRepository _repository;

    public ActionCaseCommandHandler(
                        ICaseManagementRepository icmrepo)
    {
        _repository = icmrepo;
    }

    public async Task<bool> HandleAsync(ActionCaseCommand command)
    {
        await new Validators.ActionCaseCommandValidator().ValidateAsync(command);
        switch (command.Action)
        {
            case CaseManagementActionEnum.Assign:
            case CaseManagementActionEnum.Open:
            case CaseManagementActionEnum.Close:
                return await _repository.Action(command.CRMCaseId, command.NewStatus.Adapt<CRMCaseStatus>());

            default:
                throw new InvalidDataException("System is unable to process the specified Action!");
        }
    }
}
