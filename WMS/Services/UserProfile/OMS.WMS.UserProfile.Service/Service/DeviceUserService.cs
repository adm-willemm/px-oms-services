namespace OMS.WMS.UserProfile.Service.Service;

public sealed class DeviceUserService : IDeviceUserService
{
    private readonly IRepositoryService<DeviceUser> _deviceUserRepository;

    public DeviceUserService(IRepositoryService<DeviceUser> deviceUserRepository)
    {
        _deviceUserRepository = deviceUserRepository;
    }

    public async Task<SpResponse> CreateDeviceUserAsync(DeviceUser deviceUser)   
    {
        var result = await _deviceUserRepository.CreateAsync(deviceUser);
        return result.GetSpCreateResponse<DeviceUser>();
    } 

}