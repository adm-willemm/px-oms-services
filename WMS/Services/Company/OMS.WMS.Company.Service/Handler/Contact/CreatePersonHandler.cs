using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.Contacts;

namespace OMS.WMS.Company.Service.Handler.Contact;

public class CreatePersonHandler : IRequestHandler<CreatePersonCommand, OMSResponse>
{
    private readonly IContactService _contactService;
    private readonly ICompanyService _companyService;
    public CreatePersonHandler(IContactService contactService, ICompanyService companyService)
    {
        _contactService = contactService;
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(CreatePersonCommand request, CancellationToken cancellationToken)
    {
        var result = await _contactService.GetPersonByIdNumber(request.CreatePersonRequest.IDNumber);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result, CustomResponseMessages.AlreadyExists("Person"));

        var company = await _companyService.GetCompanyById(request.CompanyId);
        if (company.IsNull())
            return OMSResponse.CustomExistsResponse(result, CustomResponseMessages.NotFound("Company"));

        var response = await _contactService.CreatePerson(request.CreatePersonRequest, request.CompanyId);

        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(result).Adapt<PersonDto>());
    }
}