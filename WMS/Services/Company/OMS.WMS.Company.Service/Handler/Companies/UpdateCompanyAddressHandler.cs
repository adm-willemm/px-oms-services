using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Data.Requests.Companies;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class UpdateCompanyAddressHandler : IRequestHandler<UpdateCompanyAddressCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public UpdateCompanyAddressHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyAddressCommand request, CancellationToken cancellationToken)
    {
        var companyAddressRequest = request.UpdateCompanyAddressRequest;
        var result = await _companyService.GetCompanyById(companyAddressRequest.CompanyId);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result, CompanyServiceCustomMessages.CompanyNotFound);

        var companyAddressResult = await _companyService.GetCompanyAddress(companyAddressRequest.CompanyId, companyAddressRequest.AddressId, companyAddressRequest.AddressTypeId);
        if (companyAddressResult.IsNull())
            return OMSResponse.CustomExistsResponse(companyAddressResult, AddressServiceCustomMessages.AddressNotFound);

        companyAddressResult = UpdateCompanyAddress(companyAddressResult, companyAddressRequest);
        if (!await _companyService.UpdateCompanyAddress(companyAddressResult))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(companyAddressResult).Adapt<CompanyAddressDto>());
    }

    private static CompanyAddress UpdateCompanyAddress(CompanyAddress company, UpdateCompanyAddressRequest updateCompanyAddressRequest)
    {
        company.AddressId = updateCompanyAddressRequest.AddressId;
        company.AddressTypeId = updateCompanyAddressRequest.AddressTypeId;
        company.IsPrimary = updateCompanyAddressRequest.IsPrimary;
        return company;
    }
}