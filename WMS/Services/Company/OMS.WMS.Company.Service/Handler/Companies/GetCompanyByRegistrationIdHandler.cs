using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Data.Responses.Companies;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetCompanyByRegistrationIdHandler : IRequestHandler<GetCompanyByRegistrationIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public GetCompanyByRegistrationIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(GetCompanyByRegistrationIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _companyService.GetCompanyByRegistrationId(request.RegistrationId);
            return OMSResponse.CustomExistsResponse(response.Adapt<List<CompanyProfileResponse>>());
    }
}