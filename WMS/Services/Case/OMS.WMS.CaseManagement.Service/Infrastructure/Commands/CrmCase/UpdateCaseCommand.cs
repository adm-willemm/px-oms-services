using OMS.WMS.CaseManagement.Service.Models.Input;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class UpdateCaseCommand : IRequest<OMSResponse>
{
    public UpdateCaseInputModel UpdateCaseInputModel { get; }

    public UpdateCaseCommand(UpdateCaseInputModel model)
    {
        UpdateCaseInputModel = model;
    }
}
