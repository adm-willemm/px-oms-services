namespace OMS.WMS.UserProfile.Api.Request
{
    public record CreateDeviceUserRequest
    {
        public Guid DeviceId { get; set; }
        public Guid PersonId { get; set; }
    }

    public record DeleteDeviceUserRequest { public Guid DeviceId { get; set; } }  

}
