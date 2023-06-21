
using AutoMapper;
using FluentValidation;

namespace OMS.WMS.Domain.CaseManagement.Data.Commands;

public class ActionCaseCommandHandler : IActionCaseCommandHandler
{
    private readonly AutoMapper.IMapper autoMapper;
    private readonly Repositories.ICaseManagementRepository _repository;

    public ActionCaseCommandHandler(
                        IMapper mpr,
                        Repositories.ICaseManagementRepository icmrepo)
    {
        this.autoMapper = mpr;
        this._repository = icmrepo;
    }

    public async Task<bool> HandleAsync(ActionCaseCommand command)
    {
        await(new Validators.ActionCaseCommandValidator()).ValidateAsync(command);
        switch (command.Action)
        {
            case WMS.Data.Enums.CaseManagementActions.Assign:
            case WMS.Data.Enums.CaseManagementActions.Open:
            case WMS.Data.Enums.CaseManagementActions.Close:
                return await _repository.Action(command.CRMCaseId, autoMapper.Map<Models.Entities.CRMCaseStatus>(command.NewStatus));

            default:
                throw new InvalidDataException("System is unable to process the specified Action!");
        }
    }
}
