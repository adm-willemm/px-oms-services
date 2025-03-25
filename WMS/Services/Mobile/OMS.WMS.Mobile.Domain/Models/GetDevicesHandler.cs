
using System.Linq.Expressions;

using Mapster;
using MediatR;

using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.EntityFrameworkCore;

namespace OMS.WMS.Mobile.Domain.Models;

public class GetDevicesHandler : IRequestHandler<GetDevicesQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.IRepositoryService<BuildingBlocks.Domain.Entities.Device> _deviceService;

    public GetDevicesHandler(BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.IRepositoryService<BuildingBlocks.Domain.Entities.Device> deviceService)
    {
        _deviceService = deviceService;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(GetDevicesQuery query, CancellationToken cancellationToken)
    {
        Expression<Func<BuildingBlocks.Domain.Entities.Device, bool>> query_filter = BuildFilterParams(query.filter);
        var response = await _deviceService.GetPagedAsync(
                                                query.pagination, query_filter,
                                                query => query
                                                            .Include(e => e.Person).ThenInclude(p => p.Warehouse)
                                                            .Include(e => e.DeviceStatus),
                                                orderBy: query.pagination.SortBy);
        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomExistsResponse(
                    new
                    {
                        data = response.EntityData?.Adapt<List<GetDeviceResponse>>(),
                        RecordCount = response.TotalCount,
                        CurrentPage = query.pagination.Page,
                        PageSize = query.pagination.PageSize,
                        OrderBy = query.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)query.pagination.PageSize)
                    });
    }
    private static Expression<Func<BuildingBlocks.Domain.Entities.Device, bool>> BuildFilterParams(GetDevicesFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<BuildingBlocks.Domain.Entities.Device, bool>> predicate = e => true;

        if (filter.Id.HasValue && filter.Id != Guid.Empty)
        {
            predicate = predicate.And(e => e.Id == filter.Id);
        }
        if (filter.PersonId.HasValue && filter.PersonId != Guid.Empty)
        {
            predicate = predicate.And(e => e.Person.Id == filter.PersonId);
        }
        if (filter.WarehouseId.HasValue && filter.WarehouseId != Guid.Empty)
            {
                predicate = predicate.And(e => e.Person.Warehouse != null && e.Person.Warehouse.Id == filter.WarehouseId);
        }

        if (filter.DeviceStatusId != null && filter.DeviceStatusId.Length > 0 && filter.DeviceStatusId.All(e => e != 0))
        {
            predicate = predicate.And(e => filter.DeviceStatusId.Contains(e.DeviceStatusId));
        }

        if (!string.IsNullOrEmpty(filter.DeviceName))
        {
            predicate = predicate.And(e => e.DeviceName.Contains(filter.DeviceName));
        }
        if (!string.IsNullOrEmpty(filter.SerialNo))
        {
            predicate = predicate.And(e => e.SerialNo.Contains(filter.SerialNo));
        }
        if (!string.IsNullOrEmpty(filter.IMEI_1))
        {
            predicate = predicate.And(e => e.IMEI_1.Contains(filter.IMEI_1));
        }
        if (!string.IsNullOrEmpty(filter.IMEI_2))
        {
            predicate = predicate.And(e => e.IMEI_2.Contains(filter.IMEI_2));
        }

        if (!string.IsNullOrEmpty(filter.PersonName))
        {
            predicate = predicate.And(e => e.Person.FirstName.ToLower().Contains(filter.PersonName.ToLower()) ||
                                            e.Person.Surname.ToLower().Contains(filter.PersonName.ToLower()));
        }

        if (!string.IsNullOrEmpty(filter.WarehouseName))
        {
            predicate = predicate.And(
                            e => e.Person.Warehouse != null && e.Person.Warehouse.Description.ToLower().Contains(filter.WarehouseName.ToLower()));
        }

        if (!string.IsNullOrEmpty(filter.Brand))
        {
            predicate = predicate.And(e => e.Brand.Contains(filter.Brand));
        }

        if (!string.IsNullOrEmpty(filter.PersonFirstName))
        {
            predicate = predicate.And(e => e.Person.FirstName.ToLower().Contains(filter.PersonFirstName.ToLower()));
        }

        if (!string.IsNullOrEmpty(filter.PersonSurname))
        {
            predicate = predicate.And(e => e.Person.Surname.ToLower().Contains(filter.PersonSurname.ToLower()));
        }

        return predicate;
    }
}
