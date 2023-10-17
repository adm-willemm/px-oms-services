using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Suppliers;

namespace OMS.WMS.Company.Service.Handler.Suppliers;

public class GetAllSuppliersHandler : IRequestHandler<GetAllSuppliersQuery, OMSResponse>
{
    private readonly ISupplierService _supplierService;
    public GetAllSuppliersHandler(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    public async Task<OMSResponse> Handle(GetAllSuppliersQuery request, CancellationToken cancellationToken)
    {
        var suppliers = await _supplierService.GetAllSuppliers(request.Page, request.PageSize);     
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(suppliers).Adapt<List<SupplierDto>>());
    }
}