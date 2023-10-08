using BuildingBlocks.Infrastructure.Report;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.Warehouses;
using OMS.WMS.Warehouse.Data.Models;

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
        var result = await _warehouseService.GetAllWarehouses(request.Page, request.PageSize, request.WarehouseFilters);
        return await _reportManager.GenerateCsvReportAsync(new BuildingBlocks.Domain.Models.Request.ReportRequest { ReportData = result.Item1.ToWarehouseListResponse().Cast<object>().ToList() });
    }
}
