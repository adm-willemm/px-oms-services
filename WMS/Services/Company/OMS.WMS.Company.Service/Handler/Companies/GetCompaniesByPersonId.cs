using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetCompaniesByPersonId : IRequestHandler<GetCompaniesByPersonIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetCompaniesByPersonId(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetCompaniesByPersonIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _companyService.GetCompaniesByPersonId(query.personId);
        return OMSResponse.CustomExistsResponse(data);
    }
}