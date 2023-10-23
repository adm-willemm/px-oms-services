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

    public async Task<OMSResponse> Handle(CreateCompanyContactPersonCommand command, CancellationToken cancellationToken)
    {
        var instance = await _companyService.GetCompanyContactPerson(command.model.CompanyId, command.model.PersonId, command.model.ContactTypeId);
        if (instance != null)
            return OMSResponse.RecordExistsConflictResponse(instance.Adapt<CompanyContactPersonDto>(), "Company Contact Person already exists!");

        instance = await _companyService.CreateCompanyContactPerson(command.model.Adapt<CompanyContactPerson>());
        if (instance != null)
            return OMSResponse.SuccessResponse(instance.Adapt<CompanyContactPersonDto>());

        return OMSResponse.CustomResponse(false);
    }
}