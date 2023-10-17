using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Data.Responses.Companies;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetCompanyByIdHandler : IRequestHandler<GetCompanyByIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public GetCompanyByIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetCompanyByIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _companyService.GetCompanyById(request.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CompanyProfileResponse>>());
    }
}