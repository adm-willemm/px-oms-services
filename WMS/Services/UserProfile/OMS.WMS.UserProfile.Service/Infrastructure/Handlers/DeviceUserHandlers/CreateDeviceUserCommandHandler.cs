using OMS.WMS.UserProfile.Service.Infrastructure.Commands.DeviceUserCommands;

namespace OMS.WMS.UserProfile.Service.Infrastructure.Handlers.DeviceUserHandlers; 

public class CreateDeviceUserCommandHandler : IRequestHandler<CreateDeviceUserCommand, OMSResponse>
{
    private readonly IDeviceUserService _deviceService;

    public CreateDeviceUserCommandHandler(IDeviceUserService deviceService)
    {
        _deviceService = deviceService;
    }

    public async Task<OMSResponse> Handle(CreateDeviceUserCommand command, CancellationToken cancellationToken)
    {
        var operation = await _deviceService.CreateDeviceUserAsync(command.CreateDeviceUserInputModel.Adapt<DeviceUser>());
        return OMSResponse.CreateResponse(operation);
    }
}

