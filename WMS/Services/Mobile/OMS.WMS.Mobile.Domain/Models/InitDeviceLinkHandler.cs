
using Azure.Core;
using Mapster;

namespace OMS.WMS.Mobile.Domain.Models;

public class InitDeviceLinkHandler : MediatR.IRequestHandler<InitDeviceLinkCommand, PersonDeviceModel>
{
    private readonly Services.IDataService _dataService;

    public InitDeviceLinkHandler(Services.IDataService datasvc)
    {
        _dataService = datasvc;
    }

    public async Task<PersonDeviceModel> Handle(InitDeviceLinkCommand command, CancellationToken token)
    {
        /// todo: 
        ///     1. validate pid exists as a person
        ///     2. create person-device mapping record, using associated company-id & a new warehouse record
        if (!await _dataService.PersonExists(command.request.PersonId))
            throw new InvalidDataException($"Cant find a valid Person using specified identifier: {command.request.PersonId}");

        //  can only do ONE device-lnk ...at a time! because we want to be able to register a person on another device
        if (await _dataService.InitDeviceLlinkExists(command.request.PersonId))
            throw new InvalidDataException($"There is already an incomplete device-link action open against this person: {command.request.PersonId}");

        var personDevice = await _dataService.CreateDeviceLink(command.request, token);

        return personDevice;
    }
}
