using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Company;

public class CreateCompanyContactPersonHandler : IRequestHandler<CreateCompanyContactPersonCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    private readonly IContactService _contactService;
    public CreateCompanyContactPersonHandler(ICompanyService companyService, IContactService contactService)
    {
        _companyService = companyService;
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(CreateCompanyContactPersonCommand request, CancellationToken cancellationToken)
    {
        var newCompanyContactRequest = request.CreateCompanyContactPersonRequest;
        var companyResult = await _companyService.GetCompanyById(newCompanyContactRequest.CompanyId);
        if (companyResult.IsNull())
            return OMSResponse.CustomExistsResponse(companyResult, CustomResponseMessages.NotFound("Company"));

        var personResult = await _contactService.GetPersonByPersonId(newCompanyContactRequest.PersonId);
        if (personResult.IsNull())
            return OMSResponse.CustomExistsResponse(personResult, CustomResponseMessages.NotFound("Person"));

        var result = await _companyService.GetCompanyContactPerson(newCompanyContactRequest.CompanyId, newCompanyContactRequest.PersonId, newCompanyContactRequest.ContactTypeId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(result).Adapt<CompanyContactPersonDto>());

        var contactType = await _contactService.GetContactTypeById(newCompanyContactRequest.ContactTypeId);
        if (contactType.IsNull())
            return OMSResponse.CustomExistsResponse(contactType, CustomResponseMessages.NotFound("Contact Type"));

        result = await _companyService.CreateCompanyContactPerson(newCompanyContactRequest.Adapt<CompanyContactPerson>());

        if (result.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(result).Adapt<CompanyContactPersonDto>());
    }
}