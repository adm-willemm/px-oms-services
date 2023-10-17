using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class UpdateRetailerProfileStatusHandler : IRequestHandler<UpdateRetailerProfileStatusCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public UpdateRetailerProfileStatusHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(UpdateRetailerProfileStatusCommand request, CancellationToken cancellationToken)
    {
        var retailerStatusRequest = request.UpdateRetailerStatusRequest;
        var response = await _retailerService.GetRetailerById(retailerStatusRequest.RetailerId);
        if (response.IsNull())
            return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<RetailerProfileDto>(), CustomResponseMessages.NotFound("Retailer Profile"));

        response.RetailerStatusId = retailerStatusRequest.RetailerStatusId;
        response.IsActive = false;

        var result = await _retailerService.UpdateRetailerProfile(response);
        return OMSResponse.CustomResponse(result);
    }
}