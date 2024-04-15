namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class AssignUserToCrmTeamCommand : IRequest<OMSResponse>
{
    public AssignUserToTeamInputModel AssignUserToTeamInputModel { get; }

    public AssignUserToCrmTeamCommand(AssignUserToTeamInputModel model)
    {
        AssignUserToTeamInputModel = model;
    }
}
