using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Data;
using OMS.WMS.Retailer.Service.Command.Company;

namespace OMS.WMS.Retailer.Service.Handler.Companies;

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
            return OMSResponse.CustomObjectExistsResponse(result.ToCompanyResponse());

        var response = await _companyService.CreateCompany(request.CreateCompanyRequest);
        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(response.ToCompanyResponse());
    }
}