using OMS.WMS.CaseManagement.Service.Models.Input;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public record DeleteCaseNoteCommand : IRequest<OMSResponse>
{
    public DeleteCaseNoteInputModel DeleteCaseNoteInput { get; }

    public DeleteCaseNoteCommand(DeleteCaseNoteInputModel model)
    {
        DeleteCaseNoteInput = model;
    }
}
