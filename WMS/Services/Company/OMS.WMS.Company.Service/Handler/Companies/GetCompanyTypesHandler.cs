using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetCompanyTypesHandler : IRequestHandler<GetCompanyTypesQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetCompanyTypesHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetCompanyTypesQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyService.GetCompanyTypes(), "No Company Type record/s found!");
    }
}
