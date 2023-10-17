using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Service.Command.Retailer;

using Mapster;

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
            return OMSResponse.CustomExistsResponse(response.Adapt<RetailerProfileDto>());

        response.RetailerStatusId = retailerStatusRequest.RetailerStatusId;
        response.IsActive = false;
        if (!await _retailerService.UpdateRetailerProfile(response))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(response.Adapt<RetailerProfileDto>());
    }
}