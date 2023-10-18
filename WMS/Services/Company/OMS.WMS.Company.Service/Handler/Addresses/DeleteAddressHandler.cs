using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Company.Service.Command.Contacts;

namespace OMS.WMS.Company.Service.Handler.Addresses;

public class DeleteAddressHandler : IRequestHandler<DeleteAddressCommand, OMSResponse>
{
    private readonly IContactService _contactService;
    public DeleteAddressHandler(IContactService contactService)
    {
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(DeleteAddressCommand request, CancellationToken cancellationToken)
    {
        var address = await _contactService.GetAddressById(request.AddressId);
        if (address.IsNull())
            return OMSResponse.CustomExistsResponse(address, CustomResponseMessages.NotFound("Address"));

        address.IsActive = false;
        address.IsDeleted = true;

        var result = await _contactService.UpdateAddress(address);
        return OMSResponse.CustomResponse(result);
    }
}
