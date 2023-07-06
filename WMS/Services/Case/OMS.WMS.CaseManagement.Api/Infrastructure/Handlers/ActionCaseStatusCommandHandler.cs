using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Enums;
using Mapster;
using MediatR;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;
using OMS.WMS.CaseManagement.Api.Infrastructure.Validators;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class ActionCaseStatusCommandHandler : IRequestHandler<ActionCaseStatusCommand, bool>
{
    private readonly ICaseManagementRepository _repository;

    public ActionCaseStatusCommandHandler( 
                        ICaseManagementRepository icmrepo)
    {
        _repository = icmrepo;
    }

    public async Task<bool> Handle(ActionCaseStatusCommand command, CancellationToken cancellationToken)
    {
        await new ActionCaseStatusCommandValidator().ValidateAsync(command); 
        switch (command.ActionCaseStatusInputModel.Action)
        {
            case CaseManagementActionEnum.Assign:
            case CaseManagementActionEnum.Open: 
            case CaseManagementActionEnum.Close:
                return await _repository.Action(command.ActionCaseStatusInputModel.CRMCaseId,
                    command.ActionCaseStatusInputModel.NewStatus.Adapt<CRMCaseStatus>());

            default:
                throw new InvalidDataException("System is unable to process the specified Action!");
        }
    }
}

