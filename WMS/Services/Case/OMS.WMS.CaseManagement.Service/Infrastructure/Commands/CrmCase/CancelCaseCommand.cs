namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class CancelCaseCommand : IRequest<OMSResponse>
{
    public CancelCaseInputModel CancelCaseInputModel { get; }

    public CancelCaseCommand(CancelCaseInputModel model)
    { 
        CancelCaseInputModel = model;
    }
}
