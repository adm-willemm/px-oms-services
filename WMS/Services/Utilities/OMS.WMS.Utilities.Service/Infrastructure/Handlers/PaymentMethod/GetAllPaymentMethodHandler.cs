using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllPaymentMethodHandler : IRequestHandler<GetAllPaymentMethodQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllPaymentMethodHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllPaymentMethodQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllPaymentMethod();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<PaymentMethodDto>>());
    }
}