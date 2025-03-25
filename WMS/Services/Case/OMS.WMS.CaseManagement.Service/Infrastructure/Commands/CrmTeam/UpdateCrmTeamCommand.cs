namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class UpdateCrmTeamCommand : IRequest<OMSResponse>
{
    public UpdateCrmTeamInputModel UpdateCrmTeamInputModel { get; }

    public UpdateCrmTeamCommand(UpdateCrmTeamInputModel model)
    {
        UpdateCrmTeamInputModel = model;
    }
}
