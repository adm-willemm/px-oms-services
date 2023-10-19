using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetAllCompanyContactsHandler : IRequestHandler<GetAllCompanyContactsQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetAllCompanyContactsHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetAllCompanyContactsQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyService.GetAllCompanyContacts(query.CompanyId), "No Company Contact record/s found!");
    }
}
