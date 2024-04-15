namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class AddCrmTeamCommand : IRequest<OMSResponse>
{
    public CreateCrmTeamInputModel AddCrmTeamInputModel { get; }

    public AddCrmTeamCommand(CreateCrmTeamInputModel model)
    {
        AddCrmTeamInputModel = model;
    }
}
