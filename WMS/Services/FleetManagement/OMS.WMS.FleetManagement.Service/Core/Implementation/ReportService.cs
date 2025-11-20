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
    public class ReportService : IReportService
    {
        private readonly OMSWMSDbContext _context;

        private readonly IRepositoryService<vwFleetManagement> _repositoryService;
        public ReportService(OMSWMSDbContext context, IRepositoryService<vwFleetManagement> repositoryService)
        {
            _context = context;
            _repositoryService = repositoryService;
        }
        private static Expression<Func<vwFleetManagement, bool>> BuildFilterParams(GetFleetManagementFilter filter)
        {
            if (filter == null || !filter.MustApplyFilter())
                return null;

            Expression<Func<vwFleetManagement, bool>> predicate = e => true;

            if (filter.IsActive.HasValue)
            {
                predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
            }

            if (filter.ProcessType.HasValue && filter.ProcessType >= 0)
            {
                predicate = predicate.And(e => e.Type == filter.ProcessType.Value);
            }

            if (!string.IsNullOrEmpty(filter.TryMatchVehicle))
            {
                predicate = predicate.And(e =>

                    e.VehicleRegistrationNumber.Contains(filter.TryMatchVehicle) ||
                    e.VehicleMake.Contains(filter.TryMatchVehicle) ||
                    e.VehicleModel.Contains(filter.TryMatchVehicle));
            }

            if (!string.IsNullOrEmpty(filter.VehicleRegistationNumber))
            {
                predicate = predicate.And(e =>

                    e.VehicleRegistrationNumber.Contains(filter.VehicleRegistationNumber));
            }

            if (!string.IsNullOrEmpty(filter.VehicleMake))
            {
                predicate = predicate.And(e =>

                    e.VehicleMake.Contains(filter.VehicleMake));
            }

            if (!string.IsNullOrEmpty(filter.VehicleModel))
            {
                predicate = predicate.And(e =>

                    e.VehicleModel.Contains(filter.VehicleModel));
            }

            if (filter.RegionId.HasValue && filter.RegionId.Value != Guid.Empty)
            {
                predicate = predicate.And(e => e.RegionId == filter.RegionId.Value);
            }

            if (!string.IsNullOrEmpty(filter.TryMatchDriver))
            {
                predicate = predicate.And(e => e.DriverFirstName.Contains(filter.TryMatchDriver) || e.DriverSurname.Contains(filter.TryMatchDriver));
            }

            if (!string.IsNullOrEmpty(filter.DriverFirstName))
            {
                predicate = predicate.And(e => e.DriverFirstName.Contains(filter.DriverFirstName));
            }

            if (!string.IsNullOrEmpty(filter.DriverSurname))
            {
                predicate = predicate.And(e => e.DriverSurname.Contains(filter.DriverSurname));
            }

            if (filter.DateFrom != null && filter.DateTo != null)
            {
                predicate = predicate.And(e => e.CreatedAt >= filter.DateFrom & e.CreatedAt <= filter.DateTo.Value.AddDays(1));
            }

            if (filter.TransDateFrom != null && filter.TransDateTo != null)
            {
                predicate = predicate.And(e => e.TransactionDate >= filter.TransDateFrom & e.TransactionDate <= filter.TransDateTo.Value.AddDays(1));
            }

            return predicate;
        }
        public async Task<PageData<vwFleetManagement>> GetFleetManagement(PaginationModel paginationModel, GetFleetManagementFilter filter)
        {
            Expression<Func<vwFleetManagement, bool>> query_filter = BuildFilterParams(filter);
            return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendFleetManagementIncludes(),
                                                            ((paginationModel.SortBy != string.Empty) ? paginationModel.SortBy : "CreatedAt|desc"));
        }

        public async Task<IEnumerable<vwFleetManagement>> GetPrintFleetManagement(GetFleetManagementFilter filter)
        {
            Expression<Func<vwFleetManagement, bool>> query_filter = BuildFilterParams(filter);
            return await _repositoryService.GetAsync(query_filter, query => query.ExtendFleetManagementIncludes(), orderBy: c=> c.CreatedAt);
        }
    }
}
