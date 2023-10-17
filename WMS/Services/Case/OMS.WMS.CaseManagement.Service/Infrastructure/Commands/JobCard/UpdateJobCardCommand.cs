namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;

public class UpdateJobCardCommand : IRequest<OMSResponse>
{
    public UpdateJobCardInputModel Model { get; }

    public UpdateJobCardCommand(UpdateJobCardInputModel model)
    {
        Model = model;
    }
}
