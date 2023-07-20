using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Data;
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
        var result = await _retailerService.GetRetailerById(request.CreateRetailerProfileRequest.CompanyId);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result);
        var response = await _retailerService.CreateRetailerProfile(request.CreateRetailerProfileRequest);
        if (response.IsNull())
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(response.Adapt<RetailerProfileDto>().ToCreateRetailerResponse());
    }
}