using BuildingBlocks.Domain.Models;

namespace OMS.WMS.UserProfile.Service.Infrastructure.Commands.DeviceUserCommands; 

public class CreateDeviceUserCommand : IRequest<OMSResponse>
{
    public DeviceUserDto CreateDeviceUserInputModel { get; }

    public CreateDeviceUserCommand(DeviceUserDto model)
    {
        CreateDeviceUserInputModel = model;
    }
}
