
using Mapster;

namespace OMS.WMS.Mobile.Domain.Models;

public class InitDeviceLinkHandler : MediatR.IRequestHandler<InitDeviceLinkCommand, BuildingBlocks.Domain.Models.PersonDeviceDto>
{
    private readonly Services.IDataService _dataService;

    public InitDeviceLinkHandler(Services.IDataService datasvc)
    {
        _dataService = datasvc;
    }

    public async Task<BuildingBlocks.Domain.Models.PersonDeviceDto> Handle(InitDeviceLinkCommand command, CancellationToken token)
    {
        /// todo: 
        ///     1. validate pid exists as a person
        ///     2. create person-device mapping record, using associated company-id & a new warehouse record
        if (!await _dataService.PersonExists(command.pid))
            throw new InvalidDataException($"Cant find a valid Person using specified identifier: {command.pid}");

        var personDevice = await _dataService.CreateDeviceLink(command.pid, token);

        return personDevice.Adapt<BuildingBlocks.Domain.Models.PersonDeviceDto>();
    }
}
