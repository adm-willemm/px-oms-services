using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Retailer.Service.Command.Company;

namespace OMS.WMS.Retailer.Service.Handler.Company;

public class DisableCompanyHandler : IRequestHandler<DisableCompanyCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public DisableCompanyHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(DisableCompanyCommand request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyById(request.CompanyId);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result);

        if(request.DisableCompanyRequest.IsActive)
        {
            result.IsActive = true;
            result.IsDeleted = false;
        }
        else
        {
            result.IsActive = false;
        }

        if (!await _companyService.UpdateCompany(result))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(true);
    }
}