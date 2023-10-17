using Azure;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using FluentValidation.Results;
using Mapster;
using OMS.WMS.Company.Data.Requests.Contact;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;

namespace OMS.WMS.Company.Service.Handler.Contact;

public class UpdateAddressHandler : IRequestHandler<UpdateAddressCommand, OMSResponse>
{
    private readonly IContactService _contactService;
    public UpdateAddressHandler(IContactService contactService)
    {
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(UpdateAddressCommand request, CancellationToken cancellationToken)
    {
        var addressRequest = request.UpdateAddressRequest;

        var validationResult = ValidateRequest(addressRequest);
        if (!validationResult.IsValid)
            return OMSResponse.BadRequestResponse(validationResult.Errors);

        var address = await _contactService.GetAddressById(addressRequest.AddressId);
        if (address.IsNull())
            return OMSResponse.CustomExistsResponse(address);

        address = ToAddress(address, addressRequest);
        if (!await _contactService.UpdateAddress(address))
            return OMSResponse.CustomResponse(false);

        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(address).Adapt<AddressDto>());
    }

    private static ValidationResult ValidateRequest(UpdateAddressRequest updateAddressRequest)
    => new UpdateAddressRequestValidator().Validate(updateAddressRequest);

    private static BuildingBlocks.Domain.Entities.Address ToAddress(BuildingBlocks.Domain.Entities.Address address, UpdateAddressRequest updateAddressRequest)
    {
        address.RegionId = updateAddressRequest.RegionId;
        address.Line1 = updateAddressRequest.Line1;
        address.Line2 = updateAddressRequest.Line2;
        address.Line3 = updateAddressRequest.Line3;
        address.Line4 = updateAddressRequest.Line4;
        address.PostalCode = updateAddressRequest.PostalCode;
        address.City = updateAddressRequest.City;
        address.GPSCoOrdinates = updateAddressRequest.GPSCoOrdinates;
        return address;
    }
}