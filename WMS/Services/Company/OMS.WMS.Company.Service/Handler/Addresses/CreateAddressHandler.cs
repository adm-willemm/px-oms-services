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

    public async Task<OMSResponse> Handle(CreateAddressCommand command, CancellationToken cancellationToken)
    {
        command.model.Id = Guid.NewGuid();
        command.model.IsActive = true;

        var instance = await _addressService.CreateAddress(command.model.Adapt<Address>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance.Adapt<AddressDto>());   
            
        return OMSResponse.CustomResponse(false);
    }
}