using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Data.Requests.Companies;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class UpdateCompanyContactPersonHandler : IRequestHandler<UpdateCompanyContactPersonCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    private readonly IContactService _contactService;
    public UpdateCompanyContactPersonHandler(ICompanyService companyService, IContactService contactService)
    {
        _companyService = companyService;
        _contactService = contactService;
    }
    public async Task<OMSResponse> Handle(UpdateCompanyContactPersonCommand request, CancellationToken cancellationToken)
    {
        var companyContactRequest = request.UpdateCompanyContactPersonRequest;
        var result = await _companyService.GetCompanyById(companyContactRequest.CompanyId);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result, CustomResponseMessages.NotFound("Company"));

        var companyContactResult = await _companyService.GetCompanyContactPerson(companyContactRequest.CompanyId, companyContactRequest.PersonId, companyContactRequest.ContactTypeId);
        if (companyContactResult.IsNull())
            return OMSResponse.CustomExistsResponse(companyContactResult, CustomResponseMessages.NotFound("Company Contact Person"));

        var contactType = await _contactService.GetContactTypeById(companyContactRequest.ContactTypeId);
        if (contactType.IsNull())
            return OMSResponse.CustomExistsResponse(contactType, CustomResponseMessages.NotFound("Contact Type"));

        companyContactResult = UpdateCompanyContact(companyContactResult, companyContactRequest);
        if (!await _companyService.UpdateCompanyContact(companyContactResult))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(companyContactResult).Adapt<CompanyContactPersonDto>());
    }

    private static CompanyContactPerson UpdateCompanyContact(CompanyContactPerson company, UpdateCompanyContactPersonRequest updateCompanyContactPersonRequest)
    {
        company.ContactTypeId = updateCompanyContactPersonRequest.ContactTypeId;
        company.IsPrimary = updateCompanyContactPersonRequest.IsPrimary;
        return company;
    }
}