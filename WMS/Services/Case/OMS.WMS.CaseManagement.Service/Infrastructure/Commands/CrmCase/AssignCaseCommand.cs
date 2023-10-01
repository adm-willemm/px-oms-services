using OMS.WMS.CaseManagement.Service.Models.Input;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class AssignCaseCommand : IRequest<OMSResponse>
{
    public AssignCaseInputModel AssignCaseInputModel { get; }

    public AssignCaseCommand(AssignCaseInputModel model)
    {
        AssignCaseInputModel = model;
    }
}
