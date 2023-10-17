using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Suppliers;

namespace OMS.WMS.Company.Service.Handler.Suppliers;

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
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(supplier).Adapt<SupplierDto>());
    }
}