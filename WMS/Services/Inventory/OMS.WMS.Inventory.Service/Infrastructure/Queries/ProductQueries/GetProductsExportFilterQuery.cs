using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;

public record GetProductsExportFilterQuery : IRequest<ReportResponse>
{
    public ProductCsvExportInputModel ProductFilterRequest { get; } 

    public GetProductsExportFilterQuery(ProductCsvExportInputModel model)
    {
        ProductFilterRequest = model;
    }
}
