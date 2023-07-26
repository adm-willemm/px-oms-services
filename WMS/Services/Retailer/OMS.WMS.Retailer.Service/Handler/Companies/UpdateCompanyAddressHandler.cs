using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Data.Requests.Companies;
using OMS.WMS.Retailer.Service.Command.Company;

namespace OMS.WMS.Retailer.Service.Handler.Companies;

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
        var result = await _companyService.GetCompanyById(request.CompanyId);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result);

        var companyAddressResult = await _companyService.GetCompanyAddress(request.CompanyId, companyAddressRequest.AddressId, companyAddressRequest.AddressTypeId);
        if (companyAddressResult.IsNull())
            return OMSResponse.CustomExistsResponse(companyAddressRequest);

        companyAddressResult = UpdateCompanyAddress(companyAddressResult, companyAddressRequest, request.CompanyId);
        if (!await _companyService.UpdateCompanyAddress(companyAddressResult))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(companyAddressResult.Adapt<CompanyAddressDto>());
    }

    private static CompanyAddress UpdateCompanyAddress(CompanyAddress company, UpdateCompanyAddressRequest updateCompanyAddressRequest, Guid companyId)
    {
        company.AddressId = updateCompanyAddressRequest.AddressId;
        company.CompanyId = companyId;
        company.AddressTypeId = updateCompanyAddressRequest.AddressTypeId;
        return company;
    }
}