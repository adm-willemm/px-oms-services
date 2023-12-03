
namespace OMS.WMS.Mobile.Domain.Services;

public interface IDataService
{
    Task<bool> PersonExists(Guid personId);
    Task<Guid> CreateDeviceLink(Guid personId, CancellationToken token = default);
    //Task<Models.InitDeviceLinkResult> InitiateDeviceLink(Guid personId, Guid usrSub, CancellationToken token = default);
}
