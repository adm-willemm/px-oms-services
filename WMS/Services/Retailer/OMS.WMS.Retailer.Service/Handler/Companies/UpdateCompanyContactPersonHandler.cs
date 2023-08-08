using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Data.Requests.Companies;
using OMS.WMS.Retailer.Service.Command.Company;

namespace OMS.WMS.Retailer.Service.Handler.Companies;

public class UpdateCompanyContactPersonHandler : IRequestHandler<UpdateCompanyContactPersonCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public UpdateCompanyContactPersonHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(UpdateCompanyContactPersonCommand request, CancellationToken cancellationToken)
    {
        var companyContactRequest = request.UpdateCompanyContactPersonRequest;
        var result = await _companyService.GetCompanyById(request.CompanyId);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result);

        var companyContactResult = await _companyService.GetCompanyContactPerson(request.CompanyId, companyContactRequest.PersonId, companyContactRequest.ContactTypeId);
        if (companyContactResult.IsNull())
            return OMSResponse.CustomExistsResponse(companyContactResult);

        companyContactResult = UpdateCompanyContact(companyContactResult, companyContactRequest);
        if (!await _companyService.UpdateCompanyContact(companyContactResult))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(companyContactResult.Adapt<CompanyContactPersonDto>());
    }

    private static CompanyContactPerson UpdateCompanyContact(CompanyContactPerson company, UpdateCompanyContactPersonRequest updateCompanyContactPersonRequest)
    {
        company.PersonId = updateCompanyContactPersonRequest.PersonId;
        company.ContactTypeId = updateCompanyContactPersonRequest.ContactTypeId;
        return company;
    }
}