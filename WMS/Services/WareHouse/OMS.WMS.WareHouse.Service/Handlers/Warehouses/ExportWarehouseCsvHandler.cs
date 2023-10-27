using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Report;
using Mapster;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.Warehouses;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class ExportWarehouseCsvHandler : IRequestHandler<ExportWarehouseCsvQuery, ReportResponse>
{
    private readonly IWarehouseService _warehouseService;
    private readonly IReportManager _reportManager;
    public ExportWarehouseCsvHandler(IWarehouseService warehouseService, IReportManager reportManager)
    {
        _warehouseService = warehouseService;
        _reportManager = reportManager;
    }

    public async Task<ReportResponse> Handle(ExportWarehouseCsvQuery request, CancellationToken cancellationToken)
    {
        var result = await _warehouseService.GetAllWarehouses(request.PaginationModel, request.GetWarehousesFilter);
        return await _reportManager.GenerateCsvReportAsync(new BuildingBlocks.Domain.Models.Request.ReportRequest { ReportData = result.EntityData?.Adapt<IEnumerable<WarehouseDto>>().Cast<object>().ToList() });
    }
}
