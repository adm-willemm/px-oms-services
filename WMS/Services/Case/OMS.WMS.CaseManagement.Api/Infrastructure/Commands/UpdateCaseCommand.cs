using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class UpdateCaseCommand : IRequest<bool>
{
    public UpdateCaseInputModel UpdateCaseInputModel { get; }

    public UpdateCaseCommand(UpdateCaseInputModel model)
    {
        UpdateCaseInputModel = model;
    }
}
