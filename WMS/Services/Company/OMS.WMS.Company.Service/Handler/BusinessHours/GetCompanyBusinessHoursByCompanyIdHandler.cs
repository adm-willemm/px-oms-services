using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Service.Handler.Addresses;

public class GetCompanyBusinessHoursByCompanyIdHandler : IRequestHandler<GetCompanyBusinessHoursByCompanyIdQuery, OMSResponse>
{
    private readonly IBusinessHourService _businessHourService;
    public GetCompanyBusinessHoursByCompanyIdHandler(IBusinessHourService businessHourService)
    {
        _businessHourService = businessHourService;
    }

    public async Task<OMSResponse> Handle(GetCompanyBusinessHoursByCompanyIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _businessHourService.GetCompanyBusinessHoursByCompanyId(query.CompanyId);
        return OMSResponse.CustomExistsResponse(response);
    }
}