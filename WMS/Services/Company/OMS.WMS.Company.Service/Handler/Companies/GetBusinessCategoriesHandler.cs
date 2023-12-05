using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetBusinessCategoriesHandler : IRequestHandler<GetBusinessCategoriesQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetBusinessCategoriesHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }    

    public async Task<OMSResponse> Handle(GetBusinessCategoriesQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyService.GetBusinessCategories(), "No Company Type record/s found!");
    }
}
