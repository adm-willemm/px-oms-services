using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Data;
using OMS.WMS.Retailer.Service.Command.Address;

namespace OMS.WMS.Retailer.Service.Handler.Address;

public class CreateAddressHandler : IRequestHandler<CreateAddressCommand, OMSResponse>
{
    private readonly IContactService _addressService;
    public CreateAddressHandler(IContactService addressService)
    {
        _addressService = addressService;
    }

    public async Task<OMSResponse> Handle(CreateAddressCommand request, CancellationToken cancellationToken)
    {
        var response = await _addressService.GetAddressByLinkId(request.CreateAddressRequest.LinkId);
        if (response.IsNotNull())
            return OMSResponse.CustomExistsResponse(response);

        var result = await _addressService.CreateAddress(request.CreateAddressRequest);
        if (result.IsNull())
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(result.Adapt<AddressDto>().ToCreateAddressResponse());
    }
}