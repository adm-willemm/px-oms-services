using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;

public class CreateCaseDetailsCommand : IRequest<CaseDetailsCreationOutputModel>
{
    public CreateCaseDetailsInputModel CreateCaseInputModel { get; }

    public CreateCaseDetailsCommand(CreateCaseDetailsInputModel model)
    {
        CreateCaseInputModel = model;
    }
}
