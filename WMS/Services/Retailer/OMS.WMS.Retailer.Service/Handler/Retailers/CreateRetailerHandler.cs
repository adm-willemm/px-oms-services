using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Command.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class CreateRetailerHandler : IRequestHandler<CreateRetailerCommand, OMSResponse>
{
    private readonly IRetailerService _retailerService;
    public CreateRetailerHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<OMSResponse> Handle(CreateRetailerCommand request, CancellationToken cancellationToken)
    {
        var result = await _retailerService.GetRetailerById(request.CompanyId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result);
        var response = await _retailerService.CreateRetailerProfile(request.CreateRetailerProfileRequest, request.CompanyId);
        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(response.Adapt<RetailerProfileDto>());
    }
}