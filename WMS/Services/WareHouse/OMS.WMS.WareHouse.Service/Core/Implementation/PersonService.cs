using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.WareHouse.Service.Core.Interfaces;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

public class PersonService : IPersonService
{
    private readonly OMSWMSDbContext _context;

    public PersonService(OMSWMSDbContext ctxt)
    {
        _context = ctxt;
    }    

    public async Task<Person> GetPersonById(Guid id, Guid companyId) 
        => await _context.People.SingleAsync(e => e.Id == id );

    public async Task<Person> GetManagerByWarehouseId(Guid warehouseId) 
        => await (from wh in _context.Warehouses
                    join p in _context.People on wh.ManagerId equals p.Id
                    select p).SingleAsync();
}