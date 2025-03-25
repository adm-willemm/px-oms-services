using BuildingBlocks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Intrinsics.Arm;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class CreateCaseCommandHandler : IRequestHandler<CreateCaseCommand, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;    

    public CreateCaseCommandHandler(ICRMCaseService crmCaseService, ICrmTeamService crmTeamService)
    {
        _crmCaseService = crmCaseService;        
    }

    public async Task<OMSResponse> Handle(CreateCaseCommand command, CancellationToken cancellationToken)
    {
        var model = command.CreateCaseInputModel.Adapt<CRMCase>();
        
        model.Id = Guid.NewGuid();
                       
        //Add the team to the case
        if(command.CreateCaseInputModel != null && command.CreateCaseInputModel.AssignedTeamId.HasValue)
        {
            model.CRMCaseAssignedToTeam = new CRMCaseAssignedToTeam() { CRMCaseId = model.Id, CRMTeamId = command.CreateCaseInputModel.AssignedTeamId.Value };            
        }
        else if(command.CreateCaseInputModel != null && command.CreateCaseInputModel.AssignedPersonId.HasValue)
        {
            model.CRMCaseAssignedToUser = new CRMCaseAssignedToUser() { CRMCaseId = model.Id, PersonId = command.CreateCaseInputModel.AssignedPersonId.Value };
        }

        if (model.IsCallCenterCRMCase)
        {
            if (model.IsResolved)
            {
                model.CRMCaseStatusChanges.Add(new CRMCaseStatusChange() { CRMCaseId = model.Id, IsActive = true, CRMCaseStatusId = (int)CrmCaseStatusEnum.Resolved, IsDeleted = false, Created = DateTimeOffset.Now, CreatedBy = model.CreatedBy });
            }
            else
            {
                model.CRMCaseStatusChanges.Add(new CRMCaseStatusChange() { CRMCaseId = model.Id, IsActive = true, CRMCaseStatusId = (int)CrmCaseStatusEnum.New, IsDeleted = false, Created = DateTimeOffset.Now, CreatedBy = model.CreatedBy });
            }
        }
        else
        {
            model.CRMCaseStatusChanges.Add(new CRMCaseStatusChange() { CRMCaseId = model.Id, IsActive = true, CRMCaseStatusId = (int)CrmCaseStatusEnum.New, IsDeleted = false, Created = DateTimeOffset.Now, CreatedBy = model.CreatedBy });
        }
             
        var operation = await _crmCaseService.CreateCase(model);

        if (operation != null)
            return OMSResponse.SuccessResponse(operation);

        return OMSResponse.CustomResponse(false);
    }
}

