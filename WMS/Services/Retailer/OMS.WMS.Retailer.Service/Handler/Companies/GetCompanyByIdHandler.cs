using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Company;

namespace OMS.WMS.Retailer.Service.Handler.Companies;

public class GetCompanyByIdHandler : IRequestHandler<GetCompanyByIdQuery, BaseApiResponse<CompanyDto>>
{
    private readonly ICompanyService _companyService;
    public GetCompanyByIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<BaseApiResponse<CompanyDto>> Handle(GetCompanyByIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _companyService.GetCompanyById(request.Id);
        if (response.IsNull())
            return BaseApiResponse<CompanyDto>.ErrorResponse(CompanyServiceCustomMessages.CompanyNotFound);

        return BaseApiResponse<CompanyDto>.SuccessResponse(response.Adapt<CompanyDto>());
    }
}