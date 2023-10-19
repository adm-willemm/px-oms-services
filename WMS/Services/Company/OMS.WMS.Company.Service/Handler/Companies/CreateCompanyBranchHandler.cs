using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Company;
public class CreateCompanyBranchHandler : IRequestHandler<CreateCompanyBranchCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public CreateCompanyBranchHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(CreateCompanyBranchCommand request, CancellationToken cancellationToken)
    {
        var companyBranchRequest = request.CreateCompanyBranchRequest;
        var result = await _companyService.GetCompanyByCompanyName(companyBranchRequest.TradingAs);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result.Adapt<CompanyDto>(), CustomResponseMessages.AlreadyExists("Company"));  

        result = await _companyService.CreateCompany(companyBranchRequest);
        if (result.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(result.Adapt<CompanyDto>());
    }
}