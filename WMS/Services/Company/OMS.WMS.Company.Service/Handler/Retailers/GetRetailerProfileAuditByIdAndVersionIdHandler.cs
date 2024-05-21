using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Service.Query.Company;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetRetailerProfileAuditByIdAndVersionIdHandler : IRequestHandler<GetRetailerProfileAuditByIdAndVersionIdQuery, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public GetRetailerProfileAuditByIdAndVersionIdHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(GetRetailerProfileAuditByIdAndVersionIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetRetailerProfileAuditByIdAndVersionId(query.Id, query.VersionId);
        return OMSResponse.CustomExistsResponse(response);
    }
}