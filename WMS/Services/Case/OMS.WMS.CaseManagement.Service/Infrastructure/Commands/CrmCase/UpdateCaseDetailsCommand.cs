namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class UpdateCaseDetailsCommand : IRequest<OMSResponse>
{
    public UpdateCaseDetailsInputModel UpdateCaseDetailsInputModel { get; }

    public UpdateCaseDetailsCommand(UpdateCaseDetailsInputModel model)
    {
        UpdateCaseDetailsInputModel = model;
    }
}
