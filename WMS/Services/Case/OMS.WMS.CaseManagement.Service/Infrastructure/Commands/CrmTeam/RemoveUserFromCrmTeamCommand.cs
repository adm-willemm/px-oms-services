namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class RemoveUserFromCrmTeamCommand : IRequest<OMSResponse>
{
    public RemoveUserFromTeamInputModel RemoveUserFromTeamInputModel { get; }

    public RemoveUserFromCrmTeamCommand(RemoveUserFromTeamInputModel model)
    {
        RemoveUserFromTeamInputModel = model;
    }
}
