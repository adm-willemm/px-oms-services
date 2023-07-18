using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class ActionCaseStatusCommand : IRequest<bool>
{
    public ActionCaseStatusInputModel ActionCaseStatusInputModel { get; }

    public ActionCaseStatusCommand(ActionCaseStatusInputModel model)
    {
        ActionCaseStatusInputModel = model;
    }
}
