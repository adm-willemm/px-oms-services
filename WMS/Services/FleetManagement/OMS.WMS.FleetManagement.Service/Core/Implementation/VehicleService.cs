using Azure.Core;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Filters;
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
using OMS.WMS.FleetManagement.Data.Responses;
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
    public class VehicleService : IVehicleService
    {
        private readonly OMSWMSDbContext _context;

        private readonly IRepositoryService<Vehicle> _repositoryService;
        public VehicleService(OMSWMSDbContext context, IRepositoryService<Vehicle> repositoryService)
        {
            _context = context;
            _repositoryService = repositoryService;
        }

        public async Task<Vehicle> CreateVehicle(Vehicle vehicle)
        {
            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    //Validate Registration Number is unique
                    if (vehicle.RegistrationNumber != null)
                    {
                        var existingVehicle = _context.Vehicles.AsNoTracking().Where(c => c.RegistrationNumber == vehicle.RegistrationNumber && c.IsDeleted == false).FirstOrDefault();
                        if (existingVehicle != null)
                        {
                            throw new Exception("Cannot add a vehicle with the same registration number");
                        }
                    }

                    //Validate VIN Number is unique
                    if (vehicle.VINNumber != null)
                    {
                        var existingVehicle = _context.Vehicles.AsNoTracking().Where(c => c.VINNumber == vehicle.VINNumber && c.IsDeleted == false).FirstOrDefault();
                        if (existingVehicle != null)
                        {
                            throw new Exception("Cannot add a vehicle with the same VIN number");
                        }
                    }

                    vehicle.Id = Guid.NewGuid();
                    vehicle.Created = DateTimeOffset.Now;
                    await _context.Vehicles.AddAsync(vehicle);

                    var countOfSavedEntities = await _context.SaveChangesAsync();
                    await trans.CommitAsync();

                    return vehicle;
                }
                catch (Exception)
                {
                    // Rollback transaction in case of any error
                    await trans.RollbackAsync();
                    throw;
                }
            }
        }

        public async Task<PageData<Vehicle>> GetAllVehicles(PaginationModel paginationModel, GetVehiclesFilter filter)
        {
            Expression<Func<Vehicle, bool>> query_filter = BuildFilterParams(filter);
            return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendVehicleIncludes(),
                                                            ((paginationModel.SortBy != string.Empty) ? paginationModel.SortBy : "Created|desc"));
        }
        private static Expression<Func<Vehicle, bool>> BuildFilterParams(GetVehiclesFilter filter)
        {
            if (filter == null || !filter.MustApplyFilter())
                return null;

            //if (filter == null)
            //    return null;

            Expression<Func<Vehicle, bool>> predicate = e => true;

            if (filter.IsDeleted.HasValue)
            {
                predicate = predicate.And(e => e.IsDeleted == filter.IsDeleted.Value);
            }

            if (!string.IsNullOrEmpty(filter.TryMatch))
            {
                predicate = predicate.And(e =>

                    e.RegistrationNumber.Contains(filter.TryMatch) ||
                    e.VINNumber.Contains(filter.TryMatch));
            }

            if (!string.IsNullOrEmpty(filter.Make))
            {
                predicate = predicate.And(e => e.Make.Contains(filter.Make));
            }

            if (!string.IsNullOrEmpty(filter.Model))
            {
                predicate = predicate.And(e => e.Model.Contains(filter.Model));
            }

            if (!string.IsNullOrEmpty(filter.RegistrationNumber))
            {
                predicate = predicate.And(e => e.RegistrationNumber.Contains(filter.RegistrationNumber));
            }

            if (!string.IsNullOrEmpty(filter.VINNumber))
            {
                predicate = predicate.And(e => e.VINNumber.Contains(filter.VINNumber));
            }

            if (filter.FuelTypeId.HasValue && filter.FuelTypeId >= 0)
            {
                predicate = predicate.And(e => e.FuelTypeId == filter.FuelTypeId.Value);
            }

            if (filter.FleetTypeId.HasValue && filter.FleetTypeId >= 0)
            {
                predicate = predicate.And(e => e.FleetTypeId == filter.FleetTypeId.Value);
            }

            if (filter.VehicleStatusId.HasValue && filter.VehicleStatusId >= 0)
            {
                predicate = predicate.And(e => e.VehicleStatusId == filter.VehicleStatusId.Value);
            }

            if (filter.PurchaseDate != null)
            {
                predicate = predicate.And(e => e.PurchaseDate.Year == filter.PurchaseDate.Value.Year & e.PurchaseDate.Month == filter.PurchaseDate.Value.Month
                                            & e.PurchaseDate.Day == filter.PurchaseDate.Value.Day);
            }

            if (filter.WarrantExpiryDate != null)
            {
                predicate = predicate.And(e => e.WarrantyExpiryDate.Year == filter.WarrantExpiryDate.Value.Year & e.WarrantyExpiryDate.Month == filter.WarrantExpiryDate.Value.Month
                                            & e.WarrantyExpiryDate.Day == filter.WarrantExpiryDate.Value.Day);
            }

            return predicate;
        }

        public async Task<Vehicle> GetVehicleById(Guid id)
        {
            return await _context.Vehicles.AsNoTracking().Include(c => c.FuelType).Include(c => c.FleetType).Include(c => c.Supplier).Include(c => c.VehicleStatus).Where(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateVehicle(Vehicle vehicle)
        {
            bool updated = false;

            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    //Validate Registration Number is unique
                    if (vehicle.RegistrationNumber != null)
                    {
                        var existingVehicle = _context.Vehicles.AsNoTracking().Where(c => c.RegistrationNumber == vehicle.RegistrationNumber && c.IsDeleted == false).FirstOrDefault();
                        if (existingVehicle != null)
                        {
                            if (existingVehicle.Id != vehicle.Id)
                            {
                                throw new Exception("Cannot add a vehicle with the same registration number");
                            }
                        }
                    }

                    //Validate VIN Number is unique
                    if (vehicle.VINNumber != null)
                    {
                        var existingVehicle = _context.Vehicles.AsNoTracking().Where(c => c.VINNumber == vehicle.VINNumber && c.IsDeleted == false).FirstOrDefault();
                        if (existingVehicle != null)
                        {
                            if (existingVehicle.Id != vehicle.Id)
                            {
                                throw new Exception("Cannot add a vehicle with the same VIN number");
                            }
                        }
                    }

                    vehicle.Modified = DateTimeOffset.Now;
                    _context.Entry(vehicle).State = EntityState.Modified;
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
        public async Task<IEnumerable<Vehicle>> GetAllActiveVehicles()
        {
            return await _context.Vehicles.AsNoTracking().OrderBy(c => c.RegistrationNumber).Where(c => c.VehicleStatus.Code == "Active" && c.IsDeleted == false).ToListAsync();
        }
        public async Task<bool> SoftDeleteVehicle(Guid vehicleId, Guid modifiedById)
        {
            bool updated = false;

            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    var vehicle = await _context.Vehicles.Where(c => c.Id == vehicleId).FirstOrDefaultAsync();

                    if (vehicle != null)
                    {
                        vehicle.ModifiedBy = modifiedById;
                        vehicle.Modified = DateTimeOffset.Now;
                        vehicle.IsDeleted = true;
                        _context.Entry(vehicle).State = EntityState.Modified;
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
        public async Task<IEnumerable<AllocatedVehicleResponse>> GetAllAllocatedVehicles()
        {
            var results = await (from VA in _context.VehicleAllocations.Include(c=> c.Vehicle).Where(c=> c.IsActive == true)
                           join VR in _context.VehicleReturns on VA equals VR.Allocation into VAVR
                           from c in VAVR.DefaultIfEmpty()
                           where c == null
                           select new AllocatedVehicleResponse { AllocationId = VA.Id, VehicleDescription = VA.Vehicle.Make + " " + VA.Vehicle.Model + " " + VA.Vehicle.RegistrationNumber }).ToListAsync();
            return results;
        }

        public async Task<IEnumerable<AllocatedVehicleDetailResponse>> GetAllAllocatedVehicleDetails()
        {
            var results = await (from VA in _context.VehicleAllocations.Include(c => c.Vehicle).Where(c => c.IsActive == true)
                                 join VR in _context.VehicleReturns on VA equals VR.Allocation into VAVR
                                 from c in VAVR.DefaultIfEmpty()
                                 where c == null
                                 select new AllocatedVehicleDetailResponse { AllocationId = VA.Id, 
                                     VehicleDescription = VA.Vehicle.Make + " " + VA.Vehicle.Model + " " + VA.Vehicle.RegistrationNumber,
                                 VehicleId = VA.VehicleId, DriverId = VA.DriverId, AllocationTime = VA.AllocationTime,
                                 AllocationDate = VA.AllocationDate}).ToListAsync();
            return results;
        }
    }
}
