

namespace OMS.WMS.Mobile.Domain.Models;

public class CompleteLinkHandler : MediatR.IRequestHandler<CompleteLinkCommand, bool>
{
    private readonly Services.IDataService _dataService;

    public CompleteLinkHandler(Services.IDataService datasvc)
    {
        _dataService = datasvc;
    }

    public async Task<bool> Handle(CompleteLinkCommand command, CancellationToken token)
    {
        //  check if device record exists
        if(!await _dataService.PersonDeviceExists(command.request.Mapping.DeviceId, command.request.Mapping.PersonId, command.request.Mapping.WarehouseId))
            throw new InvalidDataException($"Cant find a valid Device record for the specified Person: {command.request.Mapping.PersonId}");

        return await _dataService.UpdateDeviceLink(command.request, token);
    }
}
