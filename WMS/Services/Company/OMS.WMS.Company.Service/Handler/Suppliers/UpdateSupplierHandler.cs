using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Service.Command.Suppliers;

namespace OMS.WMS.Company.Service.Handler.Suppliers;

public class UpdateSupplierHandler : IRequestHandler<UpdateSupplierCommand, OMSResponse>
{
    private readonly ISupplierService _supplierService;
    public UpdateSupplierHandler(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    public async Task<OMSResponse> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplierRequest = request.UpdateSupplierRequest;
        var supplier = await _supplierService.GetSupplierByCompanyId(supplierRequest.CompanyId);
        if (supplier.IsNull())
            return OMSResponse.CustomExistsResponse(data: "Supplier Does not Exist");  
        
        supplier.Code = supplierRequest.Code;
        supplier.Description = supplierRequest.Description;

        if (await _supplierService.UpdateSupplier(supplier))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CustomExistsResponse(supplier.Adapt<SupplierDto>());
    }
}