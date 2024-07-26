using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetPaymentMethodByIdHandler : IRequestHandler<GetPaymentMethodByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetPaymentMethodByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetPaymentMethodByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetPaymentMethodById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<PaymentMethodDto>());
    }
}