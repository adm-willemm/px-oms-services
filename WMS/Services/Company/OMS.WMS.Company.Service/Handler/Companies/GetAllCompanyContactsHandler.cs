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
        //var response = await _companyService.GetAllCompanyContacts(query.CompanyId);        
       
        //return OMSResponse.CustomExistsResponse(response, "Company Contact record/s found!");
        throw(new  NotImplementedException());
    }
}
