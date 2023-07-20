using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Company;

namespace OMS.WMS.Retailer.Service.Handler.Companies;

public class GetCompanyByRegistrationIdHandler : IRequestHandler<GetCompanyByRegistrationIdQuery, BaseApiResponse<CompanyDto>>
{
    private readonly ICompanyService _companyService;
    public GetCompanyByRegistrationIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<BaseApiResponse<CompanyDto>> Handle(GetCompanyByRegistrationIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _companyService.GetCompanyByRegistrationId(request.RegistrationId);
        if (response.IsNull())
            return BaseApiResponse<CompanyDto>.ErrorResponse(CompanyServiceCustomMessages.CompanyNotFound);

        return BaseApiResponse<CompanyDto>.SuccessResponse(response.Adapt<CompanyDto>());
    }
}