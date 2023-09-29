using OMS.WMS.CaseManagement.Service.Models.Input;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class UpdateCaseNoteCommand : IRequest<OMSResponse>
{
    public UpdateCaseNoteInputModel UpdateCaseNoteInputModel { get; }

    public UpdateCaseNoteCommand(UpdateCaseNoteInputModel model)
    {
        UpdateCaseNoteInputModel = model;
    }
}
