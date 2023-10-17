using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Data;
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
        if (suppliers?.Count() < 1)
            return OMSResponse.CustomExistsResponse(suppliers);

        return OMSResponse.SuccessResponse(suppliers.Adapt<List<SupplierDto>>());
    }
}