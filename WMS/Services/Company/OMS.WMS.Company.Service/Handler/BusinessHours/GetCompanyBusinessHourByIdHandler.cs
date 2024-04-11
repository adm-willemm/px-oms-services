using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Service.Handler.Addresses;

public class GetCompanyBusinessHourByIdHandler : IRequestHandler<GetCompanyBusinessHourByIdQuery, OMSResponse>
{
    private readonly IBusinessHourService _businessHourService;
    public GetCompanyBusinessHourByIdHandler(IBusinessHourService businessHourService)
    {
        _businessHourService = businessHourService;
    }

    public async Task<OMSResponse> Handle(GetCompanyBusinessHourByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _businessHourService.GetCompanyBusinessHourById(query.Id);
        return OMSResponse.CustomExistsResponse(response);
    }
}