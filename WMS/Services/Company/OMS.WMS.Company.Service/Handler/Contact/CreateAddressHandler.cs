using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Service.Command.Address;

namespace OMS.WMS.Company.Service.Handler.Address;

public class CreateAddressHandler : IRequestHandler<CreateAddressCommand, OMSResponse>
{
    private readonly IContactService _addressService;
    public CreateAddressHandler(IContactService addressService)
    {
        _addressService = addressService;
    }

    public async Task<OMSResponse> Handle(CreateAddressCommand request, CancellationToken cancellationToken)
    {          
        var result = await _addressService.CreateAddress(request.CreateAddressRequest.ToAddress());
        if (result.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(result).Adapt<AddressDto>());
    }
}