namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;

public class AssignJobCardToUserCommand : IRequest<OMSResponse>
{
    public AssignCaseToUserInputModel Model { get; }

    public AssignJobCardToUserCommand(AssignCaseToUserInputModel model)
    {
        Model = model;
    }
}
