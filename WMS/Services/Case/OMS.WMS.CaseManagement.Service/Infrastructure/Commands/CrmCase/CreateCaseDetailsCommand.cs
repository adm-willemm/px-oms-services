namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class CreateCaseDetailsCommand : IRequest<OMSResponse>
{
    public CreateCaseDetailsInputModel CreateCaseDetailsInputModel { get; }

    public CreateCaseDetailsCommand(CreateCaseDetailsInputModel model)
    {
        CreateCaseDetailsInputModel = model;
    }
}
