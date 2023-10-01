using OMS.WMS.CaseManagement.Service.Models.Input;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public record DeleteCaseCommand : IRequest<OMSResponse>
{
    public DeleteCaseInputModel DeleteCaseInput { get; }

    public DeleteCaseCommand(DeleteCaseInputModel model)
    {
        DeleteCaseInput = model;
    }
}
