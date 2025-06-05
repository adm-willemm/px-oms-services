using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.Report;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.FleetManagement.Service.Handlers.Report;

public class GetFleetManagementHandler : IRequestHandler<GetFleetManagementQuery, OMSResponse>
{
    private readonly IReportService _reportService;
    public GetFleetManagementHandler(IReportService reportService)
    {
        _reportService = reportService;
    }

    public async Task<OMSResponse> Handle(GetFleetManagementQuery request, CancellationToken cancellationToken)
    {
        var data = await _reportService.GetFleetManagement(request.pagination, request.filter);
        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Data = data.EntityData,
                        CurrentPage = request.pagination.Page,
                        PageSize = request.pagination.PageSize,
                        OrderBy = request.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(data.TotalCount / (double)request.pagination.PageSize)
                    });
    }
}