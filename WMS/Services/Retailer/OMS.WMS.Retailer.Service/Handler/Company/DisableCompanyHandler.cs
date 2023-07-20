using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Retailer.Service.Command.Company;

namespace OMS.WMS.Retailer.Service.Handler.Company;

public class DisableCompanyHandler : IRequestHandler<DisableCompanyCommand, BaseApiResponse<bool>>
{
    private readonly ICompanyService _companyService;
    public DisableCompanyHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<BaseApiResponse<bool>> Handle(DisableCompanyCommand request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyById(request.CompanyId);
        if (result.IsNull())
            return BaseApiResponse<bool>.CustomExistsResponse();

        result.IsActive = request.DisableCompanyRequest.IsActive;
        if (!await _companyService.DisableCompany(result))
            return BaseApiResponse<bool>.ErrorResponse(CompanyServiceCustomMessages.CompanyStatusNotUpdated);
        return BaseApiResponse<bool>.SuccessResponse(true);
    }
}