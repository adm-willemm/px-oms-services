using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;

public class UpdateCaseDetailsCommand : IRequest<OMSResponse>
{
    public UpdateCaseDetailsInputModel UpdateCaseDetailsInputModel { get; }

    public UpdateCaseDetailsCommand(UpdateCaseDetailsInputModel model)
    {
        UpdateCaseDetailsInputModel = model;
    }
}
