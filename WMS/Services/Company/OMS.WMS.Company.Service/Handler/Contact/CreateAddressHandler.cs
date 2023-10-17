using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Service.Command.Address;

namespace OMS.WMS.Company.Service.Handler.Address;
using BuildingBlocks.Domain.Entities;

public class CreateAddressHandler : IRequestHandler<CreateAddressCommand, OMSResponse>
{
    private readonly IContactService _addressService;
    public CreateAddressHandler(IContactService addressService)
    {
        _addressService = addressService;
    }

    public async Task<OMSResponse> Handle(CreateAddressCommand request, CancellationToken cancellationToken)
    {
        var createAddressRequest = request.CreateAddressRequest;
        var result = await _addressService.CreateAddress(createAddressRequest.Adapt<Address>());
        if (result.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(result).Adapt<AddressDto>());
    }
}