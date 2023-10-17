using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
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
            return OMSResponse.CustomExistsResponse(companyResult);

        var personResult = await _contactService.GetPersonByPersonId(newCompanyContactRequest.PersonId);

        if (personResult.IsNull())
            return OMSResponse.CustomExistsResponse(personResult);

        var result = await _companyService.GetCompanyContactPerson(newCompanyContactRequest.CompanyId, newCompanyContactRequest.PersonId, newCompanyContactRequest.ContactTypeId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result);

        var contactType = await _contactService.GetContactTypeById(newCompanyContactRequest.ContactTypeId);
        if (contactType.IsNull())
            return OMSResponse.BadRequestResponse("Contact Type Does Not Exist");

        var response = await _companyService.CreateCompanyContactPerson(newCompanyContactRequest, newCompanyContactRequest.CompanyId);

        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(response.Adapt<CompanyContactPersonDto>());
    }
}