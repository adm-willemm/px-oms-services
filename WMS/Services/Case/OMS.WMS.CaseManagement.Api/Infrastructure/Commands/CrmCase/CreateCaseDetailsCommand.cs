using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;

public class CreateCaseDetailsCommand : IRequest<OMSResponse>
{
    public CreateCaseDetailsInputModel CreateCaseDetailsInputModel { get; }

    public CreateCaseDetailsCommand(CreateCaseDetailsInputModel model)
    {
        CreateCaseDetailsInputModel = model;
    }
}
