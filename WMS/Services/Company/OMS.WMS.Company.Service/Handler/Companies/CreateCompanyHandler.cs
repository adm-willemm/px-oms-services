using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Data.Responses.Companies;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;
using BuildingBlocks.Domain.Entities;

public class CreateCompanyHandler : IRequestHandler<CreateCompanyCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public CreateCompanyHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyByCompanyName(request.CreateCompanyRequest.TradingAs);
        if (result.IsNotNull())
            return OMSResponse.CustomObjectExistsResponse(result.Adapt<CompanyProfileResponse>());

        var response = await _companyService.CreateCompany(request.CreateCompanyRequest);
        if (response.IsNotNull())
            return OMSResponse.SuccessResponse(response.Adapt<CompanyProfileResponse>());
            
        return OMSResponse.CustomResponse(false);
    }
}