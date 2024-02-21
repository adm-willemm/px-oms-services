namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;

public class UpdateJobCardOperatingTimeCommand : IRequest<OMSResponse>
{
    public Models.Input.CrmJobCardOperatingTime Model { get; }

    public UpdateJobCardOperatingTimeCommand(Models.Input.CrmJobCardOperatingTime model)
    {
        Model = model;
    }
}
