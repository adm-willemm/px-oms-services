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
using MongoDB.Bson.Serialization.Serializers;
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
    public class VehicleReturnService : IVehicleReturnService
    {
        private readonly OMSWMSDbContext _context;
        private readonly IRepositoryService<VehicleReturn> _repositoryService;
        public VehicleReturnService(OMSWMSDbContext context, IRepositoryService<VehicleReturn> repositoryService)
        {
            _context = context;
            _repositoryService = repositoryService;
        }

        public async Task<VehicleReturn> CreateVehicleReturn(VehicleReturn vehicleReturn)
        {
            if (await this.IsVehicleAlreadyReturned(vehicleReturn))
            {
                throw new Exception("The vehicle has already been returned");
            }

            if (!await this.IsVehicleReturnGreaterThanAllocation(vehicleReturn))
            {
                throw new Exception("The vehicle return date & time is not greater that the allocation date & time");
            }

            if (this.IsVehicleReturnDateGreaterThanToday(vehicleReturn))
            {
                throw new Exception("The vehicle return date cannot be greater than today");
            }

            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    vehicleReturn.Id = Guid.NewGuid();
                    vehicleReturn.IsActive = true;
                    vehicleReturn.Created = DateTimeOffset.Now;
                    await _context.VehicleReturns.AddAsync(vehicleReturn);

                    var countOfSavedEntities = await _context.SaveChangesAsync();
                    await trans.CommitAsync();

                    return vehicleReturn;
                }
                catch (Exception)
                {
                    // Rollback transaction in case of any error
                    await trans.RollbackAsync();
                    throw;
                }
            }
        }

        public async Task<PageData<VehicleReturn>> GetAllVehiclesReturn(PaginationModel paginationModel, GetVehiclesReturnFilter filter)
        {
            Expression<Func<VehicleReturn, bool>> query_filter = BuildFilterParams(filter);
            return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendVehicleReturnIncludes(),
                                                            ((paginationModel.SortBy != string.Empty) ? paginationModel.SortBy : "Created|desc"));
        }

        private static Expression<Func<VehicleReturn, bool>> BuildFilterParams(GetVehiclesReturnFilter filter)
        {
            if (filter == null || !filter.MustApplyFilter())
                return null;

            Expression<Func<VehicleReturn, bool>> predicate = e => true;

            if (!string.IsNullOrEmpty(filter.TryMatchVehicle))
            {
                predicate = predicate.And(e =>

                    e.Allocation.Vehicle.RegistrationNumber.Contains(filter.TryMatchVehicle) ||
                    e.Allocation.Vehicle.Make.Contains(filter.TryMatchVehicle) ||
                    e.Allocation.Vehicle.Model.Contains(filter.TryMatchVehicle) ||
                    e.Allocation.Vehicle.VINNumber.Contains(filter.TryMatchVehicle));
            }

            if (filter.IsActive.HasValue)
            {
                predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
            }

            if (filter.RegionId.HasValue && filter.RegionId.Value != Guid.Empty)
            {
                predicate = predicate.And(e => e.Allocation.RegionId == filter.RegionId.Value);
            }

            if (filter.VehicleId.HasValue && filter.VehicleId.Value != Guid.Empty)
            {
                predicate = predicate.And(e => e.Allocation.VehicleId == filter.VehicleId.Value);
            }

            if (!string.IsNullOrEmpty(filter.VehicleMake))
            {
                predicate = predicate.And(e => e.Allocation.Vehicle.Make.Contains(filter.VehicleMake));
            }

            if (!string.IsNullOrEmpty(filter.VehicleModel))
            {
                predicate = predicate.And(e => e.Allocation.Vehicle.Model.Contains(filter.VehicleModel));
            }

            if (!string.IsNullOrEmpty(filter.VehicleRegistationNumber))
            {
                predicate = predicate.And(e => e.Allocation.Vehicle.RegistrationNumber.Contains(filter.VehicleRegistationNumber));
            }

            if (!string.IsNullOrEmpty(filter.VehicleVINNumber))
            {
                predicate = predicate.And(e => e.Allocation.Vehicle.VINNumber.Contains(filter.VehicleVINNumber));
            }

            if (filter.DriverId.HasValue && filter.DriverId.Value != Guid.Empty)
            {
                predicate = predicate.And(e => e.Allocation.DriverId == filter.DriverId.Value);
            }

            if (!string.IsNullOrEmpty(filter.RegionName))
            {
                predicate = predicate.And(e => e.Allocation.Region.Description.Contains(filter.RegionName));
            }

            if (!string.IsNullOrEmpty(filter.DriverFirstName))
            {
                predicate = predicate.And(e => e.Allocation.Driver.FirstName.Contains(filter.DriverFirstName));
            }

            if (!string.IsNullOrEmpty(filter.DriverSurname))
            {
                predicate = predicate.And(e => e.Allocation.Driver.Surname.Contains(filter.DriverSurname));
            }

            if (!string.IsNullOrEmpty(filter.TryMatchDriver))
            {
                predicate = predicate.And(e => e.Allocation.Driver.FirstName.Contains(filter.TryMatchDriver) || e.Allocation.Driver.Surname.Contains(filter.TryMatchDriver));
            }

            if (filter.AllocationDate != null)
            {
                predicate = predicate.And(e => e.Allocation.AllocationDate.Year == filter.AllocationDate.Value.Year & e.Allocation.AllocationDate.Month == filter.AllocationDate.Value.Month
                                            & e.Allocation.AllocationDate.Day == filter.AllocationDate.Value.Day);
            }

            if (filter.ReturnDate != null)
            {
                predicate = predicate.And(e => e.ReturnDate.Year == filter.ReturnDate.Value.Year & e.ReturnDate.Month == filter.ReturnDate.Value.Month
                                            & e.ReturnDate.Day == filter.ReturnDate.Value.Day);
            }

            return predicate;
        }

        public async Task<VehicleReturn> GetVehicleReturnById(Guid id)
        {
            return await _context.VehicleReturns.AsNoTracking()
                .Include(c => c.Allocation)
                .ThenInclude(c => c.Region)
                .Include(c => c.Allocation)
                .ThenInclude(c => c.Driver)
                .Include(c => c.Allocation)
                .ThenInclude(c => c.Vehicle)
                .Include(c => c.Allocation)
                .ThenInclude(c => c.FleetType).Where(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateVehicleReturn(VehicleReturn vehicleReturn)
        {
            bool updated = false;

            if (await this.IsVehicleAlreadyReturned(vehicleReturn))
            {
                throw new Exception("A vehicle cannot be returned to more than one driver on the same day");
            }

            if (await this.IsDriverAlreadyReturned(vehicleReturn, true))
            {
                throw new Exception("A driver cannot be returned to more than one vehicle on the same day");
            }

            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    vehicleReturn.Modified = DateTimeOffset.Now;
                    _context.Entry(vehicleReturn).State = EntityState.Modified;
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

        public async Task<bool> SoftDeleteVehicleReturn(Guid vehicleReturnId, Guid modifiedById)
        {
            bool updated = false;

            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    var vehicleReturn = await _context.VehicleReturns.Where(c => c.Id == vehicleReturnId).FirstOrDefaultAsync();

                    if (vehicleReturn != null)
                    {
                        vehicleReturn.ModifiedBy = modifiedById;
                        vehicleReturn.Modified = DateTimeOffset.Now;
                        vehicleReturn.IsActive = false;
                        _context.Entry(vehicleReturn).State = EntityState.Modified;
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

        public async Task<bool> IsVehicleReturnGreaterThanAllocation(VehicleReturn vehicleReturn)
        {
            bool isGreater = false;

            var savedAllocation = await _context.VehicleAllocations.AsNoTracking().Where(c => c.Id == vehicleReturn.AllocationId).FirstOrDefaultAsync();

            if (savedAllocation != null)
            {
                if (savedAllocation.AllocationDate.Year == vehicleReturn.ReturnDate.Year &&
                    savedAllocation.AllocationDate.Month == vehicleReturn.ReturnDate.Month &&
                    savedAllocation.AllocationDate.Day == vehicleReturn.ReturnDate.Day)
                {
                    if (vehicleReturn.ReturnTime > savedAllocation.AllocationTime)
                    {
                        isGreater = true;
                    }
                    else
                    {
                        isGreater = false;
                    }
                }
                else if (vehicleReturn.ReturnDate.Date > savedAllocation.AllocationDate.Date)
                {
                    isGreater = true;
                }
                else
                {
                    isGreater = false;
                }
            }

            return isGreater;
        }

        public async Task<bool> IsVehicleAlreadyReturned(VehicleReturn vehicleReturn)
        {
            bool isReturned = false;

            var savedReturn = await _context.VehicleReturns.AsNoTracking().Where(c => c.AllocationId == vehicleReturn.AllocationId).FirstOrDefaultAsync();

            if (savedReturn != null)
            {
                isReturned = true;
            } 

            return isReturned;
        }

        public bool IsVehicleReturnDateGreaterThanToday(VehicleReturn vehicleReturn)
        {
            bool isGreater = false;

            if (vehicleReturn.ReturnDate.Date > DateTimeOffset.Now)
            {
                isGreater = true;
            }
            return isGreater;
        }

        public async Task<bool> IsDriverAlreadyReturned(VehicleReturn vehicleReturn, bool IsUpdate = false)
        {
            bool isreturned = false;
            var savedVehicleReturn = await _context.VehicleReturns.AsNoTracking().Where(c => c.Allocation.DriverId == vehicleReturn.Id  &&
            (c.ReturnDate.Year == vehicleReturn.ReturnDate.Year & c.ReturnDate.Month == vehicleReturn.ReturnDate.Month
                                            & c.ReturnDate.Day == vehicleReturn.ReturnDate.Day)).FirstOrDefaultAsync();

            if (savedVehicleReturn != null)
            {
                if (IsUpdate)
                {
                    if (savedVehicleReturn.Id == vehicleReturn.Id)
                    {
                        isreturned = false;
                    }
                    else
                    {
                        isreturned = true;
                    }
                }
                else
                {
                    isreturned = true;
                }
            }

            return isreturned;
        }
    }
}
