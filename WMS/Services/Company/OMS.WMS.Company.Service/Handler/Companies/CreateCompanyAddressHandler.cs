using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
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
            return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(result).Adapt<CompanyAddressDto>(), CompanyAddressServiceCustomMessages.CompanyAddressAlreadyExists);
        result = await _companyService.CreateCompanyAddress(newCompanyAddressRequest, newCompanyAddressRequest.CompanyId);
        if (result.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(result).Adapt<CompanyAddressDto>());
    }
}