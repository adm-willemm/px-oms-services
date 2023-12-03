
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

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
    /// <param name="personId">selected person</param>
    /// <returns>true if person checks out otherwise false</returns>
    public async Task<bool> PersonExists(Guid personId)
    {
        return await context.People.SingleOrDefaultAsync(e => e.Id == personId) != null;
    }
    public async Task<Guid> CreateDeviceLink(Guid personId, CancellationToken token = default)
    {
        var person = await context.People.Include(e => e.Companies).SingleAsync(e => e.Id == personId, token);
        var whType = await context.WarehouseTypes.SingleAsync(e => e.Code == "MOB", token);
        var dvcStatus = await context.DeviceStatuses.SingleAsync(e => e.Code == "REG-LNK", token);
        var personDevice = new BuildingBlocks.Domain.Entities.PersonDevice
        {
            PersonId = personId,
            Warehouse = new BuildingBlocks.Domain.Entities.Warehouse
            {
                Code = person.Id.ToString(),
                Description = $"{person.EmployeeNumber}|{person.Surname}, {person.FirstName}",
                CompanyId = person.CompanyId,
                GPSLocation = string.Empty,
                WarehouseTypeId = whType.Id
            },
            Device = new BuildingBlocks.Domain.Entities.Device
            {
                DeviceStatusId = dvcStatus.Id
            }
        };

        await context.PersonDevices.AddAsync(personDevice, token);
        await context.SaveChangesAsync(true);

        return personDevice.Device.Id;
    }
}
