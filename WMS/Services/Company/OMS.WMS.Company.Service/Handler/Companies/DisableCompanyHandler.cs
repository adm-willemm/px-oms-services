using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Company;

//public class DisableCompanyHandler : IRequestHandler<DisableCompanyCommand, OMSResponse>
//{
//    private readonly ICompanyService _companyService;
//    public DisableCompanyHandler(ICompanyService companyService)
//    {
//        _companyService = companyService;
//    }

//    public async Task<OMSResponse> Handle(DisableCompanyCommand request, CancellationToken cancellationToken)
//    {
//        var disableCompanyRequest = request.DisableCompanyRequest;
//        var result = await _companyService.GetCompanyById(disableCompanyRequest.CompanyId);
//        if (result.IsNull())
//            return OMSResponse.CustomExistsResponse(result, CustomResponseMessages.NotFound("Company"));

//        if(request.DisableCompanyRequest.IsActive)
//        {
//            result.IsActive = true;
//            result.IsDeleted = false;
//        }
//        else
//        {
//            result.IsActive = false;
//        }

//        if (!await _companyService.UpdateCompany(result))
//            return OMSResponse.CustomResponse(false);
//        return OMSResponse.SuccessResponse(true);
//    }
//}