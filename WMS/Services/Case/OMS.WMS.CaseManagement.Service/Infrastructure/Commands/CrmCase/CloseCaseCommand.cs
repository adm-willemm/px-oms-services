namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;

public class CloseCaseCommand : IRequest<OMSResponse>
{
    public CloseCaseInputModel CloseCaseInputModel { get; }

    public CloseCaseCommand(CloseCaseInputModel model)
    {
        CloseCaseInputModel = model;
    }
}
