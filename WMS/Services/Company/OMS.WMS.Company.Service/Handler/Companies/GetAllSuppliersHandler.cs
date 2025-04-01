using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetAllSuppliersHandler : IRequestHandler<GetAllSuppliersQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetAllSuppliersHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }    

    public async Task<OMSResponse> Handle(GetAllSuppliersQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyService.GetAllSuppliers(), "Supplier record/s found!");
    }
}
