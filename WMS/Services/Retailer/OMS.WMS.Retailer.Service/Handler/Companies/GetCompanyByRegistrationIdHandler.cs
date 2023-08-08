using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Company;

namespace OMS.WMS.Retailer.Service.Handler.Companies;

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
        if (response.IsNull())
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<CompanyDto>());
    }
}