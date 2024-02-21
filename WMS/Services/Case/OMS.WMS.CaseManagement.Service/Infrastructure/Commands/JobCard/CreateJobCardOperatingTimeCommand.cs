namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;

public class CreateJobCardOperatingTimeCommand : IRequest<OMSResponse>
{
    public Models.Input.CrmJobCardOperatingTime Model { get; }

    public CreateJobCardOperatingTimeCommand(Models.Input.CrmJobCardOperatingTime model)
    {
        Model = model;
    }
}
