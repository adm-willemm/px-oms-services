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
        var instance = await _contactService.GetAddressById(request.AddressId);
        if (instance.IsNull())
            return OMSResponse.CustomExistsResponse(instance, "Address record not found!");

        instance.IsDeleted = true;
        var result = await _contactService.UpdateAddress(instance);

        return OMSResponse.CustomResponse(result);
    }
}
