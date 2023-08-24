using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Command.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class UpdateRetailerProfileStatusHandler : IRequestHandler<UpdateRetailerProfileStatusCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public UpdateRetailerProfileStatusHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService; 
    }

    public async Task<OMSResponse> Handle(UpdateRetailerProfileStatusCommand request, CancellationToken cancellationToken)
    {
        var response = await _retailerService.GetRetailerById(request.RetailerId);
        if (response.IsNull())
            return OMSResponse.CustomExistsResponse(response.Adapt<RetailerProfileDto>());

        response.RetailerStatusId = request.UpdateRetailerStatusRequest.RetailerStatusId;
        response.IsActive = false;
        if(!await _retailerService.UpdateRetailerProfile(response))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(response.Adapt<RetailerProfileDto>());
    }
}