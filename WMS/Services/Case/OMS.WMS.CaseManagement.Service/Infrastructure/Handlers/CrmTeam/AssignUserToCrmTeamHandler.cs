using BuildingBlocks.Domain.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class AssignUserToCrmTeamHandler : IRequestHandler<AssignUserToCrmTeamCommand, OMSResponse>
{
    private readonly ICrmTeamService _crmTeamService;
    public AssignUserToCrmTeamHandler(ICrmTeamService crmTeamService)
    {
        _crmTeamService = crmTeamService;
    }

    public async Task<OMSResponse> Handle(AssignUserToCrmTeamCommand command, CancellationToken cancellationToken)
    {
        var existingCrmTeam = await _crmTeamService.GetCrmTeamByIdAsync(command.AssignUserToTeamInputModel.CRMTeamId);

        if (existingCrmTeam.IsNull())
            return OMSResponse.CustomResponse(false, existingCrmTeam, "Team does not exist!");

        var isTeamMember = await _crmTeamService.GetCheckIfUserIsATeamMemberAsync(command.AssignUserToTeamInputModel.CRMTeamId, command.AssignUserToTeamInputModel.PersonId);
        if (isTeamMember)
            return OMSResponse.CustomResponse(false, isTeamMember, "User is already a team member!");


        var operation = await _crmTeamService.AssignUserToCrmTeamAsync(command.AssignUserToTeamInputModel.CRMTeamId, command.AssignUserToTeamInputModel.PersonId);
        return OMSResponse.CreateResponse(operation);
    }
}

