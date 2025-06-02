using Azure;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.FleetManagement.Service.Core.Interfaces;
using OMS.WMS.FleetManagement.Service.Query.Report;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.FleetManagement.Service.Handlers.Report;

public class GetPrintFleetManagementHandler : IRequestHandler<GetPrintFleetManagementQuery, OMSResponse>
{
    private readonly IReportService _reportService;
    public GetPrintFleetManagementHandler(IReportService reportService)
    {
        _reportService = reportService;
    }

    public async Task<OMSResponse> Handle(GetPrintFleetManagementQuery request, CancellationToken cancellationToken)
    {
        var data = await _reportService.GetPrintFleetManagement(request.filter);
        return OMSResponse.CustomExistsResponse(data);
    }
}