using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;

public class DeleteCaseCommand : IRequest<bool>
{
    public DeleteCaseInputModel DeleteCaseInputModel { get; }

    public DeleteCaseCommand(DeleteCaseInputModel model)
    {
        DeleteCaseInputModel = model;
    }
}
