using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Data.Requests.Companies;
using OMS.WMS.Company.Service.Command.Company;
using OMS.WMS.Company.Data;
using Mapster;
using OMS.WMS.Company.Data.Responses.Companies;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class UpdateCompanyHandler : IRequestHandler<UpdateCompanyCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public UpdateCompanyHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
    {
        var updateCompanyRequest = request.UpdateCompanyRequest;
        var result = await _companyService.GetCompanyById(updateCompanyRequest.Id);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result, CustomResponseMessages.NotFound("Company"));

        result = UpdateCompany(result, updateCompanyRequest);

        if (!await _companyService.UpdateCompany(result))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(result.Adapt<CompanyProfileResponse>());
    }

    private static BuildingBlocks.Domain.Entities.Company UpdateCompany(BuildingBlocks.Domain.Entities.Company company, Data.Requests.Companies.Company updateCompanyRequest)
    {
        company.CompanyTypeId = updateCompanyRequest.CompanyTypeId;
        company.CKRegNo = updateCompanyRequest.CKRegNo;
        company.Code = updateCompanyRequest.Code;
        company.CompanyName = updateCompanyRequest.CompanyName;
        company.TradingAs = updateCompanyRequest.TradingAs;
        company.RegionId = updateCompanyRequest.RegionId;
        company.BusinessCategory = updateCompanyRequest.BusinessCategory;
        company.IsVatRegistered = updateCompanyRequest.IsVatRegistered;
        company.VatRegNumber = updateCompanyRequest.VatRegNumber;
        company.TaxName = updateCompanyRequest.TaxName;
        company.MerchantId = updateCompanyRequest.MerchantId;
        company.SequenceNumber = updateCompanyRequest.SequenceNumber;
        company.LibraryDir = updateCompanyRequest.LibraryDir;
        company.BBBEECertificate = updateCompanyRequest.BBBEECertificate;
        company.BBBEEAffidavit = updateCompanyRequest.BBBEEAffidavit;
        company.EvoClientId = updateCompanyRequest.EvoClientId;
        company.EvoIntegrated = updateCompanyRequest.EvoIntegrated;
        company.IsExported = updateCompanyRequest.IsExported;
        return company;
    }
}