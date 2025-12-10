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
    public class VehicleFuelService : IVehicleFuelService
    {
        private readonly OMSWMSDbContext _context;
        private readonly IRepositoryService<VehicleFuel> _repositoryService;
        public VehicleFuelService(OMSWMSDbContext context, IRepositoryService<VehicleFuel> repositoryService)
        {
            _context = context;
            _repositoryService = repositoryService;
        }

        public async Task<VehicleFuel> CreateVehicleFuel(VehicleFuel vehicleFuel)
        {
            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    vehicleFuel.Id = Guid.NewGuid();
                    vehicleFuel.IsActive = true;
                    vehicleFuel.Created = DateTimeOffset.Now;
                    await _context.VehicleFuels.AddAsync(vehicleFuel);

                    var countOfSavedEntities = await _context.SaveChangesAsync();
                    await trans.CommitAsync();

                    return vehicleFuel;
                }
                catch (Exception)
                {
                    // Rollback transaction in case of any error
                    await trans.RollbackAsync();
                    throw;
                }
            }
        }

        public async Task<PageData<VehicleFuel>> GetAllVehiclesFuel(PaginationModel paginationModel, GetVehiclesFuelFilter filter)
        {
            Expression<Func<VehicleFuel, bool>> query_filter = BuildFilterParams(filter);
            return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendVehicleFuelIncludes(),
                                                            ((paginationModel.SortBy != string.Empty) ? paginationModel.SortBy : "Created|desc"));
        }

        private static Expression<Func<VehicleFuel, bool>> BuildFilterParams(GetVehiclesFuelFilter filter)
        {
            if (filter == null || !filter.MustApplyFilter())
                return null;

            Expression<Func<VehicleFuel, bool>> predicate = e => true;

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

            if (filter.SupplierId.HasValue && filter.SupplierId.Value != Guid.Empty)
            {
                predicate = predicate.And(e => e.SupplierId == filter.SupplierId.Value);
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

            if (!string.IsNullOrEmpty(filter.SupplierName))
            {
                predicate = predicate.And(e => e.Supplier.CompanyName.Contains(filter.SupplierName) || e.Supplier.TradingAs.Contains(filter.SupplierName));
            }

            if (!string.IsNullOrEmpty(filter.TryMatchSupplier))
            {
                predicate = predicate.And(e => e.Supplier.CompanyName.Contains(filter.TryMatchSupplier) || e.Supplier.TradingAs.Contains(filter.TryMatchSupplier));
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

            if (filter.FuelTypeId.HasValue && filter.FuelTypeId >= 0)
            {
                predicate = predicate.And(e => e.FuelTypeId == filter.FuelTypeId.Value);
            }

            if (filter.PurchaseDate != null)
            {
                predicate = predicate.And(e => e.PurchaseDate.Year == filter.PurchaseDate.Value.Year & e.PurchaseDate.Month == filter.PurchaseDate.Value.Month
                                            & e.PurchaseDate.Day == filter.PurchaseDate.Value.Day);
            }

            return predicate;
        }


        public async Task<VehicleFuel> GetVehicleFuelById(Guid id)
        {
            return await _context.VehicleFuels.AsNoTracking().Include(c => c.Vehicle).Include(c => c.FuelType).Include(c => c.Supplier).Include(c => c.Driver).Include(c => c.VehicleFuelSlipDocuments).ThenInclude(c => c.Document).Where(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateVehicleFuel(VehicleFuel vehicleFuel)
        {
            bool updated = false;

            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    vehicleFuel.Modified = DateTimeOffset.Now;
                    _context.Entry(vehicleFuel).State = EntityState.Modified;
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

        public async Task<bool> SoftDeleteVehicleFuel(Guid vehicleFuelId, Guid modifiedById)
        {
            bool updated = false;

            using (var trans = _context.Database.BeginTransaction())
            {
                try
                {
                    var vehicleFuel = await _context.VehicleFuels.Where(c => c.Id == vehicleFuelId).FirstOrDefaultAsync();

                    if (vehicleFuel != null)
                    {
                        vehicleFuel.ModifiedBy = modifiedById;
                        vehicleFuel.Modified = DateTimeOffset.Now;
                        vehicleFuel.IsActive = false;
                        _context.Entry(vehicleFuel).State = EntityState.Modified;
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
    }
}
