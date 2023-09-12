using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Retailer.Service.Command.Contacts;

namespace OMS.WMS.Retailer.Service.Handler.Contact;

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
            return OMSResponse.CustomExistsResponse(address);

        address.IsActive = false;
        address.IsDeleted = true;

        if (!await _contactService.UpdateAddress(address))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(address);
    }
}
