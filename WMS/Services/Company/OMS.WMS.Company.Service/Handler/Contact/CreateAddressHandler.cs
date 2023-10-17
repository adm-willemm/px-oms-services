
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Domain = BuildingBlocks.Domain;

using Mapster;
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
        var result = await _addressService.CreateAddress(request.CreateAddressRequest.Adapt<Domain.Entities.Address>());
        if (result.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(result.Adapt<Domain.Models.AddressDto>());
    }
}