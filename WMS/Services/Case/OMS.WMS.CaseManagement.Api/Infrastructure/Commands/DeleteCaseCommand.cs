using OMS.WMS.CaseManagement.Api.Request;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class DeleteCaseCommand : IRequest<bool>
{
    public DeleteCaseInputModel DeleteCaseInputModel { get; }

    public DeleteCaseCommand(DeleteCaseInputModel model) 
    {
        DeleteCaseInputModel = model;
    }
}
