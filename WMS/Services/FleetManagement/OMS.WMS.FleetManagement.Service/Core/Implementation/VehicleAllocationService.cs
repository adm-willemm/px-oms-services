using Azure.Core;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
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
using System.Diagnostics.Eventing.Reader;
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
    public class VehicleAllocationService : IVehicleAllocationService
    {
        private readonly OMSWMSDbContext _context;
        private readonly IRepositoryService<VehicleAllocation> _repositoryService;
        private readonly IVehicleService _vehicleService;
        public VehicleAllocationService(OMSWMSDbContext context, IRepositoryService<VehicleAllocation> repositoryService, IVehicleService vehicleService)
        {
            _context = context;
            _repositoryService = repositoryService;
            _vehicleService = vehicleService;
        }

        public async Task<VehicleAllocation> CreateVehicleAllocation(VehicleAllocation vehicleAllocation)
        {
            var currentVehicleAllocations = await _vehicleService.GetAllAllocatedVehicleDetails();

            if (currentVehicleAllocations != null)
            {
                if (currentVehicleAllocations.Count() > 0)
                {
                    var existingVehicleAllocations = currentVehicleAllocations.Where(c => c.VehicleId == vehicleAllocation.VehicleId).ToList();
                    if (existingVehicleAllocations != null)
                    {
                        if (existingVehicleAllocations.Count() > 0)
                        {
                            throw new Exception("The Vehicle needs to be first returned before it can be allocated");
                        }
                    }

                    var existingDriverAllocations = currentVehicleAllocations.Where(c => c.DriverId == vehicleAllocation.DriverId).ToList();
                    if (existingDriverAllocations != null)
                    {
                        if (existingDriverAllocations.Count() > 0)
                        {
                            throw new Exception("A driver cannot be allocated to more than one vehicle");
                        }
                    }
                }
            }

            if (await this.IsVehicleAlreadyAllocatedSameDay(vehicleAllocation))
            {
                var vehicleAllocations = await _context.VehicleAllocations.Include(c=> c.VehicleReturns).Where(c => c.VehicleId == vehicleAllocation.VehicleId &&
        (c.AllocationDate.Year == vehicleAllocation.AllocationDate.Year & c.AllocationDate.Month == vehicleAllocation.AllocationDate.Month
                                        & c.AllocationDate.Day == vehicleAllocation.AllocationDate.Day)).ToListAsync();
                foreach (var allocation in vehicleAllocations)
                {
                    if (allocation.VehicleReturns != null)
                    {
                        if (allocation.VehicleReturns.Count() > 0)
                        {
                            var returnTime = allocation.VehicleReturns.FirstOrDefault().ReturnTime;

                            if (vehicleAllocation.AllocationTime <= returnTime)
                            {
                                throw new Exception("The Vehicle Allocation Time cannot be less than an existing Vehicle Return Time on the Same Day");
                            }
                        }
                    }
                }
            }
            else
            {
                if (currentVehicleAllocations != null)
                {
                    if (currentVehicleAllocations.Count() > 0)
                    {
                        var vehicleAllocations = currentVehicleAllocations.Where(c => c.VehicleId == vehicleAllocation.VehicleId).ToList();
                        if (vehicleAllocations != null)
                        {
                            if (vehicleAllocations.Count() > 0)
                            {
                                throw new Exception("The Vehicle needs to be first returned before it can be allocated");
                            }
                        }
                    }
                }
            }

            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    vehicleAllocation.Id = Guid.NewGuid();
                    vehicleAllocation.IsActive = true;
                    vehicleAllocation.Created = DateTimeOffset.Now;
                    await _context.VehicleAllocations.AddAsync(vehicleAllocation);

                    var countOfSavedEntities = await _context.SaveChangesAsync();
                    await trans.CommitAsync();

                    return vehicleAllocation;
                }
                catch (Exception)
                {
                    // Rollback transaction in case of any error
                    await trans.RollbackAsync();
                    throw;
                }
            }
        }

        public async Task<PageData<VehicleAllocation>> GetAllVehiclesAllocation(PaginationModel paginationModel, GetVehiclesAllocationFilter filter)
        {
            Expression<Func<VehicleAllocation, bool>> query_filter = BuildFilterParams(filter);
            return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendVehicleAllocationIncludes(),
                                                            ((paginationModel.SortBy != string.Empty) ? paginationModel.SortBy : "Created|desc"));
        }

        private static Expression<Func<VehicleAllocation, bool>> BuildFilterParams(GetVehiclesAllocationFilter filter)
        {
            if (filter == null || !filter.MustApplyFilter())
                return null;

            Expression<Func<VehicleAllocation, bool>> predicate = e => true;


            if (filter.IsActive.HasValue)
            {
                predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
            }

            if (!string.IsNullOrEmpty(filter.TryMatchVehicle))
            {
                predicate = predicate.And(e =>

                    e.Vehicle.RegistrationNumber.Contains(filter.TryMatchVehicle) ||
                    e.Vehicle.Make.Contains(filter.TryMatchVehicle) ||
                    e.Vehicle.Model.Contains(filter.TryMatchVehicle) ||
                    e.Vehicle.VINNumber.Contains(filter.TryMatchVehicle));
            }

            if (filter.RegionId.HasValue && filter.RegionId.Value != Guid.Empty)
            {
                predicate = predicate.And(e => e.RegionId == filter.RegionId.Value);
            }

            if (filter.VehicleId.HasValue && filter.VehicleId.Value != Guid.Empty)
            {
                predicate = predicate.And(e => e.VehicleId == filter.VehicleId.Value);
            }

            if (!string.IsNullOrEmpty(filter.VehicleMake))
            {
                predicate = predicate.And(e => e.Vehicle.Make.Contains(filter.VehicleMake));
            }

            if (!string.IsNullOrEmpty(filter.VehicleModel))
            {
                predicate = predicate.And(e => e.Vehicle.Model.Contains(filter.VehicleModel));
            }

            if (!string.IsNullOrEmpty(filter.VehicleRegistationNumber))
            {
                predicate = predicate.And(e => e.Vehicle.RegistrationNumber.Contains(filter.VehicleRegistationNumber));
            }

            if (!string.IsNullOrEmpty(filter.VehicleVINNumber))
            {
                predicate = predicate.And(e => e.Vehicle.VINNumber.Contains(filter.VehicleVINNumber));
            }

            if (filter.DriverId.HasValue && filter.DriverId.Value != Guid.Empty)
            {
                predicate = predicate.And(e => e.DriverId == filter.DriverId.Value);
            }

            if (!string.IsNullOrEmpty(filter.RegionName))
            {
                predicate = predicate.And(e => e.Region.Description.Contains(filter.RegionName));
            }

            if (!string.IsNullOrEmpty(filter.DriverFirstName))
            {
                predicate = predicate.And(e => e.Driver.FirstName.Contains(filter.DriverFirstName));
            }

            if (!string.IsNullOrEmpty(filter.DriverSurname))
            {
                predicate = predicate.And(e => e.Driver.Surname.Contains(filter.DriverSurname));
            }

            if (!string.IsNullOrEmpty(filter.TryMatchDriver))
            {
                predicate = predicate.And(e => e.Driver.FirstName.Contains(filter.TryMatchDriver) || e.Driver.Surname.Contains(filter.TryMatchDriver));
            }

            if (filter.AllocationDate != null)
            {
                predicate = predicate.And(e => e.AllocationDate.Year == filter.AllocationDate.Value.Year & e.AllocationDate.Month == filter.AllocationDate.Value.Month
                                            & e.AllocationDate.Day == filter.AllocationDate.Value.Day);
            }

            return predicate;
        }

        public async Task<VehicleAllocation> GetVehicleAllocationById(Guid id)
        {
            return await _context.VehicleAllocations.AsNoTracking().Include(c => c.Region).Include(c => c.Driver).Include(c => c.Vehicle).Include(c => c.FleetType).Where(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateVehicleAllocation(VehicleAllocation vehicleAllocation)
        {
            bool updated = false;

            if (await this.IsVehicleAlreadyAllocated(vehicleAllocation, true))
            {
                throw new Exception("A vehicle cannot be allocated to more than one driver on the same day");
            }

            if (await this.IsDriverAlreadyAllocated(vehicleAllocation, true))
            {
                throw new Exception("A driver cannot be allocated to more than one vehicle on the same day");
            }

            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    vehicleAllocation.Modified = DateTimeOffset.Now;
                    _context.Entry(vehicleAllocation).State = EntityState.Modified;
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

        public async Task<bool> SoftDeleteVehicleAllocation(Guid vehicleAllocationId, Guid modifiedById)
        {
            bool updated = false;

            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    var vehicleAllocation = await _context.VehicleAllocations.Where(c => c.Id == vehicleAllocationId).FirstOrDefaultAsync();

                    if (vehicleAllocation != null)
                    {
                        vehicleAllocation.ModifiedBy = modifiedById;
                        vehicleAllocation.Modified = DateTimeOffset.Now;
                        vehicleAllocation.IsActive = false;
                        _context.Entry(vehicleAllocation).State = EntityState.Modified;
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

        public async Task<bool> IsVehicleAlreadyAllocated(VehicleAllocation vehicleAllocation, bool IsUpdate = false)
        {
            bool isAllocated = false;
            var savedVehicleAllocation = await _context.VehicleAllocations.AsNoTracking().Where(c => c.VehicleId == vehicleAllocation.VehicleId && c.IsActive == true &&
            (c.AllocationDate.Year == vehicleAllocation.AllocationDate.Year & c.AllocationDate.Month == vehicleAllocation.AllocationDate.Month
                                            & c.AllocationDate.Day == vehicleAllocation.AllocationDate.Day)).FirstOrDefaultAsync();

            if (savedVehicleAllocation != null)
            {
                if (IsUpdate)
                {
                    if (savedVehicleAllocation.Id == vehicleAllocation.Id)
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

        public async Task<bool> IsVehicleAlreadyAllocatedSameDay(VehicleAllocation vehicleAllocation)
        {
            bool isAllocated = false;
            var savedVehicleAllocations = await _context.VehicleAllocations.AsNoTracking().Where(c => c.VehicleId == vehicleAllocation.VehicleId && c.IsActive == true &&
            (c.AllocationDate.Year == vehicleAllocation.AllocationDate.Year & c.AllocationDate.Month == vehicleAllocation.AllocationDate.Month
                                            & c.AllocationDate.Day == vehicleAllocation.AllocationDate.Day)).ToListAsync();

            if (savedVehicleAllocations != null)
            {
                if (savedVehicleAllocations.Count > 0)
                {
                    isAllocated = true;
                }
            }

            return isAllocated;
        }

        public async Task<bool> IsDriverAlreadyAllocated(VehicleAllocation vehicleAllocation, bool IsUpdate = false)
        {
            bool isAllocated = false;
            var savedVehicleAllocation = await _context.VehicleAllocations.AsNoTracking().Where(c => c.DriverId == vehicleAllocation.DriverId && c.IsActive == true &&
            (c.AllocationDate.Year == vehicleAllocation.AllocationDate.Year & c.AllocationDate.Month == vehicleAllocation.AllocationDate.Month
                                            & c.AllocationDate.Day == vehicleAllocation.AllocationDate.Day)).FirstOrDefaultAsync();

            if (savedVehicleAllocation != null)
            {
                if (IsUpdate)
                {
                    if (savedVehicleAllocation.Id == vehicleAllocation.Id)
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
    }
}
