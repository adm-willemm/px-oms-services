using Azure;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetPersonCompanysByPersonIdHandler : IRequestHandler<GetPersonCompanysByPersonIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetPersonCompanysByPersonIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetPersonCompanysByPersonIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _companyService.GetPersonCompanysByPersonId(query.personId);
        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Companies = data
                    });
    }
}