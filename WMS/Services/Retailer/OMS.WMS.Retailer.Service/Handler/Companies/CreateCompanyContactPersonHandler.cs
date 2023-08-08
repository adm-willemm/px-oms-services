using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Command.Company;

namespace OMS.WMS.Retailer.Service.Handler.Company;

public class CreateCompanyContactPersonHandler : IRequestHandler<CreateCompanyContactPersonCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public CreateCompanyContactPersonHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(CreateCompanyContactPersonCommand request, CancellationToken cancellationToken)
    {

        var newCompanyContactRequest = request.CreateCompanyContactPersonRequest;
        var result = await _companyService.GetCompanyContactPerson(request.CompanyId, newCompanyContactRequest.PersonId, newCompanyContactRequest.ContactTypeId);
        if (result.IsNotNull())
            return OMSResponse.CustomExistsResponse(result);

        var response = await _companyService.CreateCompanyContactPerson(newCompanyContactRequest, request.CompanyId);

        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(response.Adapt<CompanyContactPersonDto>());
    }
}