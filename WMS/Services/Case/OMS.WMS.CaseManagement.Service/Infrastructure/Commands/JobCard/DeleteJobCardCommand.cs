namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;

public record DeleteJobCardCommand : IRequest<OMSResponse>
{
    public DeleteJobCardInputModel Model { get; }

    public DeleteJobCardCommand(DeleteJobCardInputModel model)
    {
        Model = model;
    }
}
