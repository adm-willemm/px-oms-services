namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class RemoveUserFromCaseCommand : IRequest<OMSResponse>
{
    public RemoveUserFromCaseInputModel RemoveUserFromCaseInputModel { get; }

    public RemoveUserFromCaseCommand(RemoveUserFromCaseInputModel model)
    {
        RemoveUserFromCaseInputModel = model;
    }
} 
