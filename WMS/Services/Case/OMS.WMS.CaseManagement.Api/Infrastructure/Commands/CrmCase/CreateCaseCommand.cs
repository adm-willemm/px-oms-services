using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;

public class CreateCaseCommand : IRequest<Guid>
{
    public CreateCaseInputModel CreateCaseInputModel { get; }

    public CreateCaseCommand(CreateCaseInputModel model)
    {
        CreateCaseInputModel = model;
    }
}
