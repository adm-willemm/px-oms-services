namespace OMS.WMS.UserProfile.Service.Contract
{
    public interface IDeviceUserService
    {
        Task<SpResponse> CreateDeviceUserAsync(DeviceUser deviceUser);
    }
}