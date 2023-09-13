using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Data.Requests.Suppliers;
using OMS.WMS.Retailer.Service.Command.Suppliers;

namespace OMS.WMS.Retailer.Service.Handler.Suppliers;

public class CreateSupplierHandler : IRequestHandler<CreateSupplierCommand, OMSResponse>
{
    private readonly ISupplierService _supplierService;
    public CreateSupplierHandler(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    public async Task<OMSResponse> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplierRequest = request.CreateSupplierRequest;
        var supplier = await _supplierService.GetSupplierByCompanyId(request.CompanyId);
        if (supplier.IsNotNull())
            return OMSResponse.CustomExistsResponse(supplier.Adapt<SupplierDto>());

        var supplierDb = new Supplier
        {
            CompanyId = request.CompanyId,
            Code = supplierRequest.Code,
            Description = supplierRequest.Description
        };

        supplier = await _supplierService.CreateSupplier(ToSupplierDb(supplierRequest, request.CompanyId));
        if (supplier.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.CustomExistsResponse(supplier.Adapt<SupplierDto>());
    }

    private Supplier ToSupplierDb(CreateSupplierRequest supplierRequest, Guid companyId)
        => new()
        {
            Code = supplierRequest.Code,
            CompanyId = companyId,
            Description = supplierRequest.Description
        };
}
