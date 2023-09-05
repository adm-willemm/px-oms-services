using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Data.Requests.Companies;
using OMS.WMS.Retailer.Service.Command.Company;

namespace OMS.WMS.Retailer.Service.Handler.Companies;

public class UpdateCompanyHandler : IRequestHandler<UpdateCompanyCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public UpdateCompanyHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyById(request.CompanyId);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result);

        result = UpdateCompany(result, request.UpdateCompanyRequest);

        if (!await _companyService.UpdateCompany(result))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(result.Adapt<CompanyDto>());
    }

    private static BuildingBlocks.Domain.Entities.Company UpdateCompany(BuildingBlocks.Domain.Entities.Company company, UpdateCompanyRequest updateCompanyRequest)
    {
        company.CompanyTypeId = updateCompanyRequest.CompanyTypeId;
        company.CKRegNo = updateCompanyRequest.CKRegNo;
        company.Code = updateCompanyRequest.Code;
        company.RetailerName = updateCompanyRequest.RetailerName;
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