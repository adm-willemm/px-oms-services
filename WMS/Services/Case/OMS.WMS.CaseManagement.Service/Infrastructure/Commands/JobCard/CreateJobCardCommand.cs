namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;

public class CreateJobCardCommand : IRequest<OMSResponse>
{
    public CreateJobCardInputModel Model { get; }

    public CreateJobCardCommand(CreateJobCardInputModel model)
    {
        Model = model;
    }
}
