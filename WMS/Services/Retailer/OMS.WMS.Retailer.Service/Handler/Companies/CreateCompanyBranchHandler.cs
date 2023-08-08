using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Command.Company;

namespace OMS.WMS.Retailer.Service.Handler.Company;

public class CreateCompanyBranchHandler : IRequestHandler<CreateCompanyBranchCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public CreateCompanyBranchHandler(ICompanyService companyService)
    {
         _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(CreateCompanyBranchCommand request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyByCompanyName(request.CreateCompanyBranchRequest.TradingAs);
        if (result.IsNotNull())
            return OMSResponse.CustomObjectExistsResponse(result.Adapt<CompanyDto>());

        var response = await _companyService.CreateCompanyBranch(request.CreateCompanyBranchRequest, request.CompanyId);

        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(response.Adapt<CompanyDto>());
    }
}