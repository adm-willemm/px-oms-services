using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Mobile.Domain.Services;
using System.Data;

namespace OMS.WMS.Mobile.Domain.Models;

public class InitDeviceLinkHandler : IRequestHandler<InitDeviceLinkCommand, Guid>
{
    private readonly IDataService _dataService;

    public InitDeviceLinkHandler(IDataService datasvc)
    {
        _dataService = datasvc;
    }

    public async Task<Guid> Handle(InitDeviceLinkCommand command, CancellationToken token)
    {
        /// todo: 
        ///     1. validate pid exists as a person
        ///     2. create person-device mapping record, using associated company-id & a new warehouse record
        if (!await _dataService.PersonExists(command.pid))
            throw new InvalidDataException($"Cant find a valid Person using specified identifier: {command.pid}");

        return await _dataService.CreateDeviceLink(command.pid, token);
    }

    //public async Task<Guid> Handle(InitDeviceLinkCommand command, CancellationToken token)
    //{
    //    /// todo: 
    //    ///     1. validate pid exists as a person
    //    ///     2. create person-device mapping record, using associated company-id & a new warehouse record
    //    if (!await _dataService.PersonExists(command.pid))
    //        throw new InvalidDataException($"Cant find a valid Person using specified identifier: {command.pid}");

    //    return await _dataService.CreateDeviceLink(command.pid, command.sub, token);
    //}
}
