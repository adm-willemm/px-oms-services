using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Data;
using OMS.WMS.Retailer.Data.Responses.Retailers;
using OMS.WMS.Retailer.Service.Command.Retailer;

namespace OMS.WMS.Retailer.Service.Handler.Retailers;

public class CreateRetailerHandler : IRequestHandler<CreateRetailerCommand, BaseApiResponse<CreateRetailerProfileResponse>>
{
    private readonly IRetailerService _retailerService;
    public CreateRetailerHandler(IRetailerService retailerService)
    {
        _retailerService = retailerService;
    }

    public async Task<BaseApiResponse<CreateRetailerProfileResponse>> Handle(CreateRetailerCommand request, CancellationToken cancellationToken)
    {
        var response = await _retailerService.CreateRetailerProfile(request.CreateRetailerProfileRequest);
        if (response.IsNull())
            return BaseApiResponse<CreateRetailerProfileResponse>.ErrorResponse(RetailerServiceCustomMessages.RetailerNotCreated);

        return BaseApiResponse<CreateRetailerProfileResponse>.SuccessResponse(response.Adapt<RetailerProfileDto>().ToCreateRetailerResponse());
    }
}