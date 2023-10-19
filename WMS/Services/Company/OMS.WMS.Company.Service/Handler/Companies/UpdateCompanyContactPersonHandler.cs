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

    public async Task<OMSResponse> Handle(UpdateCompanyContactPersonCommand command, CancellationToken cancellationToken)
    {
        if (await _companyService.GetCompanyContactPerson(command.model.CompanyId, command.model.PersonId, command.model.ContactTypeId) == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find a Company Contact Person record to update!");

        if (await _companyService.UpdateCompanyContact(command.model.Adapt<CompanyContactPerson>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}