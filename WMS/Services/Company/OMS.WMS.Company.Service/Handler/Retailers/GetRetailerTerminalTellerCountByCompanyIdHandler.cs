using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Contacts;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Addresses;

public class GetRetailerTerminalTellerCountByCompanyId : IRequestHandler<GetRetailerTerminalTellerCountByCompanyIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerTerminalTellerCountByCompanyId(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetRetailerTerminalTellerCountByCompanyIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetRetailerTerminalTellerCountByCompanyId(request.CompanyId);
        return OMSResponse.CustomExistsResponse(response);
    }
}