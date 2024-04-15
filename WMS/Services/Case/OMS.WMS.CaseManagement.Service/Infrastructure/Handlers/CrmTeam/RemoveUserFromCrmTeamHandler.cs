using BuildingBlocks.Domain.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class RemoveUserFromCrmTeamHandler : IRequestHandler<RemoveUserFromCrmTeamCommand, OMSResponse>
{
    private readonly ICrmTeamService _crmTeamService;
    public RemoveUserFromCrmTeamHandler(ICrmTeamService crmTeamService)
    {
        _crmTeamService = crmTeamService;
    }

    public async Task<OMSResponse> Handle(RemoveUserFromCrmTeamCommand command, CancellationToken cancellationToken)
    {
        var existingCrmTeam = await _crmTeamService.GetCrmTeamByIdAsync(command.RemoveUserFromTeamInputModel.CRMTeamId);

        if (existingCrmTeam.IsNull())
            return OMSResponse.CustomResponse(false, existingCrmTeam, "Team does not exist!");

        var isTeamMember = await _crmTeamService.GetCheckIfUserIsATeamMemberAsync(command.RemoveUserFromTeamInputModel.CRMTeamId, command.RemoveUserFromTeamInputModel.PersonId);
        if (isTeamMember == false)
            return OMSResponse.CustomResponse(false, isTeamMember, "User is not a team member!");

        var operation = await _crmTeamService.RemoveUserFromCrmTeamAsync(command.RemoveUserFromTeamInputModel.CRMTeamId, command.RemoveUserFromTeamInputModel.PersonId);
        return OMSResponse.CreateResponse(operation);
    }
}

