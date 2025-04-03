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

        private readonly IRepositoryService<Vehicle> _repositoryService;
        public ReportService(OMSWMSDbContext context, IRepositoryService<Vehicle> repositoryService)
        {
            _context = context;
            _repositoryService = repositoryService;
        }
        private static Expression<Func<Vehicle, bool>> BuildFilterParams(GetFleetManagementFilter filter)
        {
            if (filter == null || !filter.MustApplyFilter())
                return null;

            Expression<Func<Vehicle, bool>> predicate = e => true;

            return predicate;
        }
        public async Task<PageData<Vehicle>> GetFleetManagement(PaginationModel paginationModel, GetFleetManagementFilter filter)
        {
            Expression<Func<Vehicle, bool>> query_filter = BuildFilterParams(filter);
            return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendVehicleIncludes(),
                                                            ((paginationModel.SortBy != string.Empty) ? paginationModel.SortBy : "Created|desc"));
        }
    }
}
