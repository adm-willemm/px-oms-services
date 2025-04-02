using Azure.Core;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using FluentEmail.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using Newtonsoft.Json;
using OMS.WMS.Data;
using OMS.WMS.FleetManagement.Data.Filters;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Pipelines;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.FleetManagement.Service.Core.Implementation
{
    public class VehicleRepairService : IVehicleRepairService
    {
        private readonly OMSWMSDbContext _context;
        private readonly IRepositoryService<VehicleRepair> _repositoryService;
        public VehicleRepairService(OMSWMSDbContext context, IRepositoryService<VehicleRepair> repositoryService)
        {
            _context = context;
            _repositoryService = repositoryService;
        }

        public async Task<VehicleRepair> CreateVehicleRepair(VehicleRepair vehicleRepair)
        {
            if (await this.IsDriverAlreadyAllocatedToRepair(vehicleRepair))
            {
                throw new Exception("A vehicle cannot be allocated to more than one driver on the same day");
            }

            if (await this.IsDriverAlreadyAllocatedToRepair(vehicleRepair))
            {
                throw new Exception("A driver cannot be allocated to more than one vehicle on the same day");
            }

            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    vehicleRepair.Id = Guid.NewGuid();
                    vehicleRepair.Created = DateTimeOffset.Now;
                    await _context.VehicleRepairs.AddAsync(vehicleRepair);

                    var countOfSavedEntities = await _context.SaveChangesAsync();
                    await trans.CommitAsync();

                    return vehicleRepair;
                }
                catch (Exception)
                {
                    // Rollback transaction in case of any error
                    await trans.RollbackAsync();
                    throw;
                }
            }
        }

        public async Task<PageData<VehicleRepair>> GetAllVehiclesRepair(PaginationModel paginationModel, GetVehiclesRepairFilter VehicleFilter)
        {
            Expression<Func<VehicleRepair, bool>> query_filter = BuildFilterParams(VehicleFilter);
            return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendVehicleRepairIncludes(),
                                                            ((paginationModel.SortBy != string.Empty) ? paginationModel.SortBy : "Created|desc"));
        }

        public async Task<VehicleRepair> GetVehicleRepairById(Guid id)
        {
            return await _context.VehicleRepairs.AsNoTracking().Include(c => c.Driver).Include(c => c.Vehicle).Include(c => c.Vehicle.FleetType).Where(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task<bool> IsDriverAlreadyAllocatedToRepair(VehicleRepair vehicleRepair, bool IsUpdate = false)
        {
            bool isAllocated = false;
            var savedVehicleAllocation = await _context.VehicleAllocations.Where(c => c.DriverId == vehicleRepair.DriverId && c.IsActive == true).FirstOrDefaultAsync();

            if (savedVehicleAllocation != null)
            {
                if (IsUpdate)
                {
                    if (savedVehicleAllocation.Id == vehicleRepair.Id)
                    {
                        isAllocated = false;
                    }
                    else
                    {
                        isAllocated = true;
                    }
                }
                else
                {
                    isAllocated = true;
                }
            }

            return isAllocated;
        }

        public async Task<bool> IsVehicleAlreadyInForRepair(VehicleRepair vehicleRepair, bool IsUpdate = false)
        {
            bool isAllocated = false;
            var savedVehicleRepair = await _context.VehicleRepairs.Where(c => c.VehicleId == vehicleRepair.VehicleId && c.IsActive == true).FirstOrDefaultAsync();

            if (savedVehicleRepair != null)
            {
                if (IsUpdate)
                {
                    if (savedVehicleRepair.Id == vehicleRepair.Id)
                    {
                        isAllocated = false;
                    }
                    else
                    {
                        isAllocated = true;
                    }
                }
                else
                {
                    isAllocated = true;
                }
            }

            return isAllocated;
        }

        public async Task<bool> SoftDeleteVehicleRepair(Guid vehicleRepairId, Guid modifiedById)
        {
            bool updated = false;

            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    var vehicleRepair = await _context.VehicleRepairs.Where(c => c.Id == vehicleRepairId).FirstOrDefaultAsync();

                    if (vehicleRepair != null)
                    {
                        vehicleRepair.ModifiedBy = modifiedById;
                        vehicleRepair.Modified = DateTimeOffset.Now;
                        vehicleRepair.IsActive = false;
                        _context.Entry(vehicleRepair).State = EntityState.Modified;
                        updated = await _context.SaveChangesAsync() > 0;
                        await trans.CommitAsync();
                    }
                }
                catch (Exception)
                {
                    // Rollback transaction in case of any error
                    await trans.RollbackAsync();
                    throw;
                }
            }
            return updated;
        }

        public async Task<bool> UpdateVehicleRepair(VehicleRepair vehicleRepair)
        {
            bool updated = false;

            if (await this.IsVehicleAlreadyInForRepair(vehicleRepair, true))
            {
                throw new Exception("A vehicle cannot be assigned to more than one driver on the same day");
            }

            if (await this.IsDriverAlreadyAllocatedToRepair(vehicleRepair, true))
            {
                throw new Exception("A driver cannot be assigned to more than one vehicle on the same day");
            }

            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    vehicleRepair.Modified = DateTimeOffset.Now;
                    _context.Entry(vehicleRepair).State = EntityState.Modified;
                    updated = await _context.SaveChangesAsync() > 0;
                    await trans.CommitAsync();
                }
                catch (Exception)
                {
                    // Rollback transaction in case of any error
                    await trans.RollbackAsync();
                    throw;
                }
            }
            return updated;
        }

        private static Expression<Func<VehicleRepair, bool>> BuildFilterParams(GetVehiclesRepairFilter filter)
        {
            if (filter == null || !filter.MustApplyFilter())
                return null;

            Expression<Func<VehicleRepair, bool>> predicate = e => true;


            if (!string.IsNullOrEmpty(filter.TryMatch))
            {
                predicate = predicate.And(e =>

                    e.Vehicle.RegistrationNumber.Contains(filter.TryMatch) ||
                    e.Vehicle.VINNumber.Contains(filter.TryMatch));
            }
           

            if (filter.VehicleId.HasValue && filter.VehicleId.Value != Guid.Empty)
            {
                predicate = predicate.And(e => e.VehicleId == filter.VehicleId.Value);
            }            

            if (!string.IsNullOrEmpty(filter.VehicleRegistationNumber))
            {
                predicate = predicate.And(e => e.Vehicle.RegistrationNumber == filter.VehicleRegistationNumber);
            }

            if (!string.IsNullOrEmpty(filter.VehicleVINNumber))
            {
                predicate = predicate.And(e => e.Vehicle.VINNumber == filter.VehicleVINNumber);
            }

            if (filter.DriverId.HasValue && filter.DriverId.Value != Guid.Empty)
            {
                predicate = predicate.And(e => e.DriverId == filter.DriverId.Value);
            }            

            if (!string.IsNullOrEmpty(filter.DriverFirstName))
            {
                predicate = predicate.And(e => e.Driver.FirstName == filter.DriverFirstName);
            }

            if (!string.IsNullOrEmpty(filter.DriverSurname))
            {
                predicate = predicate.And(e => e.Driver.Surname == filter.DriverSurname);
            }

            return predicate;
        }
    }
}
