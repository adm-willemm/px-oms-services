using BuildingBlocks.Domain.Models.Request;
using BuildingBlocks.Infrastructure.Report;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class ExportProductsToCsvHandler : IRequestHandler<GetProductsExportFilterQuery, ReportResponse>
{
    private readonly IProductService _productService;
    private readonly IReportManager _reportManager;
    public ExportProductsToCsvHandler(IProductService productService, IReportManager reportManager)
    {
        _productService = productService; 
        _reportManager = reportManager;
    }

    public async Task<ReportResponse> Handle(GetProductsExportFilterQuery query, CancellationToken cancellationToken)
    {
        var result = await _productService.GetProductsForExportByFilterAsync(query.ProductFilterRequest);
        return await _reportManager.GenerateCsvReportAsync(new ReportRequest { ReportData = result.EntityData.Adapt<IEnumerable<ProductExportOutputModel>>().Cast<object>().ToList() });
    }
}