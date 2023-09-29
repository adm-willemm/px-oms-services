using OMS.WMS.CaseManagement.Service.Models.Input;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class CreateCaseCommand : IRequest<OMSResponse>
{
    public CreateCaseInputModel CreateCaseInputModel { get; }

    public CreateCaseCommand(CreateCaseInputModel model)
    {
        CreateCaseInputModel = model;
    }
}
