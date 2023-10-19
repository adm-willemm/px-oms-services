using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.Address;

namespace OMS.WMS.Company.Service.Handler.Addresses;
using BuildingBlocks.Domain.Entities;

public class CreateAddressHandler : IRequestHandler<CreateAddressCommand, OMSResponse>
{
    private readonly IContactService _addressService;
    private readonly IRegionService _regionService;
    public CreateAddressHandler(IContactService addressService, IRegionService regionService)
    {
        _addressService = addressService;
        _regionService = regionService;
    }

    public async Task<OMSResponse> Handle(CreateAddressCommand request, CancellationToken cancellationToken)
    {
        var createAddressRequest = request.CreateAddressRequest;
        var region = await _regionService.GetRegionById(createAddressRequest.RegionId);
        if (region.IsNull())
            return OMSResponse.CustomExistsResponse(region, CustomResponseMessages.NotFound("Region"));

        var result = await _addressService.CreateAddress(createAddressRequest.Adapt<Address>());
        if (result.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(result.ReformedJson().Adapt<AddressDto>());
    }
}