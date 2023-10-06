namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class AssignCaseToTeamCommand : IRequest<OMSResponse>
{
    public AssignCaseToTeamInputModel AssignCaseToTeamInputModel { get; }

    public AssignCaseToTeamCommand(AssignCaseToTeamInputModel model)
    { 
        AssignCaseToTeamInputModel = model;
    }
}
