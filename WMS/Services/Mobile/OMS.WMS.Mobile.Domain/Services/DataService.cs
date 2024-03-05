
using Microsoft.EntityFrameworkCore;

using Mapster;
using System.Security.Cryptography;
using MongoDB.Bson.Serialization.Conventions;
using OMS.WMS.Mobile.Domain.Models;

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
        return await context.Devices
                                .Include(e => e.DeviceStatus)
                                .FirstOrDefaultAsync(e => e.PersonId == pid && e.DeviceStatus.Code == "DEV-LNK") != null;
    }
    /// <summary>
    /// create an device record with an DEV-LNK status, mobile warehouse will be created if not already exists
    /// </summary>
    /// <param name="personId"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public async Task<Models.PersonDeviceModel> CreateDeviceLink(InitDeviceLinkRequest request, CancellationToken token = default)
    {
        using (var transaction = context.Database.BeginTransaction())
        {
            try
            {
                var dvcLinkStatus = await context.DeviceStatuses.SingleAsync(e => e.Code == "DEV-LNK", token);
                var person = await context.People.Include(e => e.Companies).SingleAsync(e => e.Id == request.PersonId, token);
                var personWarehouse = await context.Warehouses.SingleOrDefaultAsync(e => e.PersonId == request.PersonId, token);

                if (personWarehouse == null)
                {
                    //  person has no mobile warehouse, create one
                    var mobWHType = await context.WarehouseTypes.SingleAsync(e => e.Code == "MOB", token);
                    var empNo = !string.IsNullOrEmpty(person.EmployeeNumber) ? person.EmployeeNumber + "|" : "";
                    var whCaption = $"{empNo}{person.Surname}, {person.FirstName}";
                    personWarehouse = new BuildingBlocks.Domain.Entities.Warehouse
                    {
                        Id = Guid.NewGuid(),
                        PersonId = request.PersonId,
                        Code = person.Id.ToString(),
                        Description = whCaption,
                        GPSLocation = string.Empty,
                        WarehouseTypeId = mobWHType.Id,
                        ManagerId = request.PersonId,
                        IsActive = true,
                        Created = DateTimeOffset.Now,
                        CreatedBy = request.CreatedBy,
                        Modified = DateTimeOffset.Now,
                        ModifiedBy = request.ModifiedBy
                    };

                    await context.Warehouses.AddAsync(personWarehouse, token);
                }

                var device = new BuildingBlocks.Domain.Entities.Device
                {
                    Id = Guid.NewGuid(),
                    PersonId = request.PersonId,
                    WarehouseId = personWarehouse.Id,
                    DeviceStatusId = dvcLinkStatus.Id,
                    IsActive = true,
                    StatusDescription = dvcLinkStatus.Description,
                    Created = DateTimeOffset.Now,
                    CreatedBy = request.CreatedBy,
                    Modified = DateTimeOffset.Now,
                    ModifiedBy = request.ModifiedBy
                };

                await context.Devices.AddAsync(device, token);
                await context.SaveChangesAsync(token);

                transaction.Commit();

                return new Models.PersonDeviceModel
                {
                    PersonId = request.PersonId,
                    WarehouseId = personWarehouse.Id,
                    DeviceId = device.Id
                };
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw;
            }
        }
    }
    public async Task<bool> PersonDeviceExists(Guid did, Guid pid, Guid whid)
    {
        return await context.Devices
                                .Include(e => e.DeviceStatus)
                                .SingleOrDefaultAsync(e => e.Id == did && e.PersonId == pid && e.DeviceStatus.Code == "DEV-LNK") != null &&
                await context.Warehouses.SingleOrDefaultAsync(e => e.Id == whid && e.PersonId == pid) != null;
    }
    public async Task<bool> UpdateDeviceLink(CompleteLinkRequest request, CancellationToken token = default)
    {
        using (var transaction = await context.Database.BeginTransactionAsync(token))
        {
            try
            {
                var dvcOpStatus = await context.DeviceStatuses.FirstOrDefaultAsync(e => e.Code == "OP", token);
                var person = await context.People.FirstOrDefaultAsync(e => e.Id == request.Model.PersonId);
                var device = await context.Devices
                                        .Include(e => e.DeviceStatus)
                                        .FirstOrDefaultAsync(e => e.Id == request.Mapping.DeviceId && e.PersonId == request.Mapping.PersonId && e.DeviceStatus.Code == "DEV-LNK");

                //  update person with ids-usr-sub
                person.ids_usr_sub = request.Mapping.ids_usr_sub;
                person.Modified = DateTimeOffset.Now;
                person.ModifiedBy = request.Model.ModifiedBy;
                context.People.Update(person);

                //  update device record details

                var createdBy = device.CreatedBy;
                var created = device.Created;

                request.Adapt(device);
                //device.Id = request.Mapping.DeviceId;
                device.DeviceId = request.Model.DeviceId;
                device.DeviceStatusId = dvcOpStatus.Id;
                device.StatusDescription = dvcOpStatus.Description;
                device.Created = created;
                device.CreatedBy = createdBy;
                device.Modified = DateTimeOffset.Now;
                device.ModifiedBy = request.Model.ModifiedBy;
                device.DeviceName = request.Model.DeviceName;
                device.DeviceType = request.Model.DeviceType;
                device.Brand = request.Model.Brand;
                device.BuildId = request.Model.BuildId;
                device.IMEI_1 = request.Model.IMEI_1;
                device.IMEI_2 = request.Model.IMEI_2;
                device.Manufacturer = request.Model.Manufacturer;
                device.ModelName = request.Model.ModelName;
                device.OSName = request.Model.OSName;
                device.OSVersion = request.Model.OSVersion;
                device.YearClass = request.Model.YearClass;
                device.WarehouseId = request.Model.WarehouseId;
                device.SerialNo = request.Model.SerialNo;
                device.PersonId = request.Model.PersonId;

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

