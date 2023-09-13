using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Suppliers;

namespace OMS.WMS.Retailer.Service.Handler.Suppliers;

public class GetSupplierByCompanyIdHandler : IRequestHandler<GetSupplierByCompanyIdQuery, OMSResponse>
{
    private readonly ISupplierService _supplierService;
    public GetSupplierByCompanyIdHandler(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    public async Task<OMSResponse> Handle(GetSupplierByCompanyIdQuery request, CancellationToken cancellationToken)
    {
        var supplier = await _supplierService.GetSupplierByCompanyId(request.CompanyId);
       if(supplier.IsNull())
            return OMSResponse.CustomExistsResponse(supplier);

        return OMSResponse.SuccessResponse(supplier.Adapt<SupplierDto>());
    }
}