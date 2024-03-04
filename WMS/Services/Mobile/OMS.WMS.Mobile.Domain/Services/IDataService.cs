
using BuildingBlocks.Domain.Entities;
using OMS.WMS.Mobile.Domain.Models;

namespace OMS.WMS.Mobile.Domain.Services;

public interface IDataService
{
    Task<bool> PersonExists(Guid pid);
    Task<bool> InitDeviceLlinkExists(Guid pid);
    Task<bool> PersonDeviceExists(Guid did, Guid pid, Guid whid);
    Task<PersonDeviceModel> CreateDeviceLink(InitDeviceLinkRequest request, CancellationToken token = default);
    Task<bool> UpdateDeviceLink(CompleteLinkRequest request, CancellationToken token = default);
    //Task<Models.InitDeviceLinkResult> InitiateDeviceLink(Guid personId, Guid usrSub, CancellationToken token = default);
}
