namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class AssignCaseToUserCommand : IRequest<OMSResponse>
{
    public AssignCaseToUserInputModel AssignCaseToUserInputModel { get; }

    public AssignCaseToUserCommand(AssignCaseToUserInputModel model)
    {
        AssignCaseToUserInputModel = model;
    }
} 
