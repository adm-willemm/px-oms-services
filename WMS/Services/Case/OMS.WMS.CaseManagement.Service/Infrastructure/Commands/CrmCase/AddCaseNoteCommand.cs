using OMS.WMS.CaseManagement.Service.Models.Input;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class AddCaseNoteCommand : IRequest<OMSResponse>
{
    public AddCaseNoteInputModel AddCaseNoteInputModel { get; }

    public AddCaseNoteCommand(AddCaseNoteInputModel model)
    {
        AddCaseNoteInputModel = model;
    }
}
