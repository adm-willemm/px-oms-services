using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Service.Handler.Addresses;

public class GetCompanyBusinessHourByCompanyIdAndBusinessDayIdHandler : IRequestHandler<GetCompanyBusinessHourByCompanyIdAndBusinessDayIdQuery, OMSResponse>
{
    private readonly IBusinessHourService _businessHourService;
    public GetCompanyBusinessHourByCompanyIdAndBusinessDayIdHandler(IBusinessHourService businessHourService)
    {
        _businessHourService = businessHourService;
    }

    public async Task<OMSResponse> Handle(GetCompanyBusinessHourByCompanyIdAndBusinessDayIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _businessHourService.GetCompanyBusinessHourByCompanyIdAndBusinessDayId(query.CompanyId, query.BusinessDayId);
        return OMSResponse.CustomExistsResponse(response);
    }
}