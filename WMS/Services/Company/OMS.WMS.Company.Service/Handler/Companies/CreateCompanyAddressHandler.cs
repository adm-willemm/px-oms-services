using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Company;

public class CreateCompanyAddressHandler : IRequestHandler<CreateCompanyAddressCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public CreateCompanyAddressHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(CreateCompanyAddressCommand request, CancellationToken cancellationToken)
    {
        var newCompanyAddressRequest = request.CreateCompanyAddressRequest;
        var result = await _companyService.GetCompanyAddress(newCompanyAddressRequest.CompanyId, newCompanyAddressRequest.AddressId, newCompanyAddressRequest.AddressTypeId);
        if (result.IsNotNull())
            return OMSResponse.CustomObjectExistsResponse(result);

        var response = await _companyService.CreateCompanyAddress(newCompanyAddressRequest, newCompanyAddressRequest.CompanyId);

        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(response.Adapt<CompanyAddressDto>());
    }
}