//using BuildingBlocks.Domain.Models;
//using BuildingBlocks.Infrastructure.ExtensionsManager;
//using BuildingBlocks.Infrastructure.Helpers;
//using Mapster;
//using OMS.WMS.Company.Data.Requests.Suppliers;
//using OMS.WMS.Company.Service.Command.Suppliers;

//namespace OMS.WMS.Company.Service.Handler.Suppliers;

//public class CreateSupplierHandler : IRequestHandler<CreateSupplierCommand, OMSResponse>
//{
//    private readonly ISupplierService _supplierService;
//    public CreateSupplierHandler(ISupplierService supplierService)
//    {
//        _supplierService = supplierService;
//    }

//    public async Task<OMSResponse> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
//    {
//        var supplierRequest = request.CreateSupplierRequest;
//        var supplier = await _supplierService.GetSupplierByCompanyId(supplierRequest.CompanyId);
//        if (supplier.IsNotNull())
//            return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(supplier).Adapt<SupplierDto>(), CustomResponseMessages.AlreadyExists("Supplier"));
        
//        supplier = await _supplierService.CreateSupplier(ToSupplierDb(supplierRequest));
//        if (supplier.IsNull())
//            return OMSResponse.CustomResponse(false);
//        return OMSResponse.CustomExistsResponse(supplier.Adapt<SupplierDto>());
//    }

//    private static Supplier ToSupplierDb(CreateSupplierRequest supplierRequest)
//        => new()
//        {
//            Code = supplierRequest.Code,
//            CompanyId = supplierRequest.CompanyId,
//            Description = supplierRequest.Description
//        };
//}
