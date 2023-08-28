using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Company;

namespace OMS.WMS.Retailer.Service.Handler.Companies;

public class GetAllCompanyContactsHandler : IRequestHandler<GetAllCompanyContactsQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public GetAllCompanyContactsHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
  
    public async Task<OMSResponse> Handle(GetAllCompanyContactsQuery request, CancellationToken cancellationToken)
    {
        var response = await _companyService.GetAllCompanyContacts(request.CompanyId);
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<CompanyContactPersonDto>>());
    }
}
