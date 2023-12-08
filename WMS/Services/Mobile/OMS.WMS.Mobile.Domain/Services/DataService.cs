
using Microsoft.EntityFrameworkCore;

using Mapster;

namespace OMS.WMS.Mobile.Domain.Services;

public class DataService : IDataService
{
    private readonly Data.OMSWMSDbContext context;

    public DataService(Data.OMSWMSDbContext ctxt)
    {
        this.context = ctxt;
    }

    /// <summary>
    /// check if person exists ...valid employee number???
    /// </summary>
    /// <param name="pid">selected person</param>
    /// <returns>true if person checks out otherwise false</returns>
    public async Task<bool> PersonExists(Guid pid)
    {
        return await context.People.SingleOrDefaultAsync(e => e.Id == pid) != null;
    }
    /// <summary>
    /// check if an existing device-link record is in progress
    /// </summary>
    /// <param name="pid"></param>
    /// <returns></returns>
    public async Task<bool> InitDeviceLlinkExists(Guid pid)
    {
        return await context.PersonDevices
                                    .Include(e => e.Device)
                                    .ThenInclude(e => e.DeviceStatus)
                                    .FirstOrDefaultAsync(e => e.PersonId == pid && e.Device.DeviceStatusId == 1) != null;
    }
    public async Task<bool> PersonDeviceExists(Guid did, Guid pid, Guid whid)
    {
        return await context.PersonDevices
                                    .Include(e => e.Device)
                                    .ThenInclude(e => e.DeviceStatus)
                                    .SingleOrDefaultAsync(e => e.DeviceId == did && e.PersonId == pid && e.WarehouseId == whid && e.Device.DeviceStatusId == 1) != null;
    }
    public async Task<BuildingBlocks.Domain.Entities.PersonDevice> CreateDeviceLink(Guid personId, CancellationToken token = default)
    {
        var person = await context.People.Include(e => e.Companies).SingleAsync(e => e.Id == personId, token);
        var whType = await context.WarehouseTypes.SingleAsync(e => e.Code == "MOB", token);
        var dvcStatus = await context.DeviceStatuses.SingleAsync(e => e.Code == "DEV-LNK", token);
        var personDevice = new BuildingBlocks.Domain.Entities.PersonDevice
        {
            PersonId = personId,
            Warehouse = new BuildingBlocks.Domain.Entities.Warehouse
            {
                Code = person.Id.ToString(),
                Description = $"{person.EmployeeNumber}|{person.Surname}, {person.FirstName}",
                CompanyId = person.Companies.FirstOrDefault() != null ? person.Companies.FirstOrDefault().Id : Guid.Parse("00000000-0000-0000-0000-000000000000"),
                GPSLocation = string.Empty,
                WarehouseTypeId = whType.Id
            },
            Device = new BuildingBlocks.Domain.Entities.Device
            {
                IsActive = true,
                DeviceStatusId = dvcStatus.Id,
                StatusDescription = dvcStatus.Description
            }
        };

        await context.PersonDevices.AddAsync(personDevice, token);
        await context.SaveChangesAsync(true);

        return personDevice;
    }
    public async Task<bool> UpdateDeviceLink(Models.CompleteLinkRequest request, CancellationToken token = default)
    {
        using (var transaction = await context.Database.BeginTransactionAsync(token))
        {
            try
            {
                //  update person-device mapping record with IDS user-id
                var personDeviceMapping = await context.PersonDevices
                                                        .SingleAsync(e =>
                                                               e.DeviceId == request.Mapping.DeviceId &&
                                                               e.PersonId == request.Mapping.PersonId &&
                                                               e.WarehouseId == request.Mapping.WarehouseId, token);
                personDeviceMapping.ids_usr_sub = request.Mapping.ids_usr_sub;
                personDeviceMapping.push_token = request.Mapping.push_token;
                context.PersonDevices.Update(personDeviceMapping);

                //  update device with data from mobile os library
                var dvcStatus = await context.DeviceStatuses.SingleAsync(e => e.Code == "OP", token);
                var device = await context.Devices
                                            .SingleAsync(e => e.Id == request.Mapping.DeviceId, token);
                request.Model.Adapt(device);
                device.Id = request.Mapping.DeviceId;
                device.DeviceStatusId = dvcStatus.Id;
                device.StatusDescription = dvcStatus.Description;
                context.Devices.Update(device);

                //  commit txn only if txn count matches exactly 2 records
                if (await context.SaveChangesAsync(token) == 2)
                {
                    await transaction.CommitAsync(token);
                    return true;
                }

                //  discrepancy wasnt handled rollback
                await transaction.RollbackAsync(token);
                return false;
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await transaction.RollbackAsync(token);
                throw;
            }
        }
    }
}

