using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Data.Requests.Companies;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class UpdateCompanyBranchHandler : IRequestHandler<UpdateCompanyBranchCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public UpdateCompanyBranchHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyBranchCommand request, CancellationToken cancellationToken)
    {
        var updateCompanyRequest = request.UpdateCompanyBranchRequest;
        var result = await _companyService.GetCompanyById(updateCompanyRequest.CompanyId);
        if (result.IsNull())
            return OMSResponse.CustomExistsResponse(result, CompanyServiceCustomMessages.CompanyNotFound);

        result = UpdateCompanyBranch(result, updateCompanyRequest);

        if (!await _companyService.UpdateCompany(result))
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(result).Adapt<CompanyDto>());
    }

    private static BuildingBlocks.Domain.Entities.Company UpdateCompanyBranch(BuildingBlocks.Domain.Entities.Company company, UpdateCompanyBranchRequest updateCompanyBranchRequest)
    {
        company.CompanyTypeId = updateCompanyBranchRequest.CompanyTypeId;
        company.CKRegNo = updateCompanyBranchRequest.CKRegNo;
        company.Code = updateCompanyBranchRequest.Code;
        company.CompanyName = updateCompanyBranchRequest.CompanyName;
        company.TradingAs = updateCompanyBranchRequest.TradingAs;
        company.RegionId = updateCompanyBranchRequest.RegionId;
        company.BusinessCategory = updateCompanyBranchRequest.BusinessCategory;
        company.IsVatRegistered = updateCompanyBranchRequest.IsVatRegistered;
        company.VatRegNumber = updateCompanyBranchRequest.VatRegNumber;
        company.TaxName = updateCompanyBranchRequest.TaxName;
        company.MerchantId = updateCompanyBranchRequest.MerchantId;
        company.SequenceNumber = updateCompanyBranchRequest.SequenceNumber;
        company.LibraryDir = updateCompanyBranchRequest.LibraryDir;
        company.BBBEECertificate = updateCompanyBranchRequest.BBBEECertificate;
        company.BBBEEAffidavit = updateCompanyBranchRequest.BBBEEAffidavit;
        company.EvoClientId = updateCompanyBranchRequest.EvoClientId;
        company.EvoIntegrated = updateCompanyBranchRequest.EvoIntegrated;
        company.IsExported = updateCompanyBranchRequest.IsExported;
        company.BillToParentCompanyId = updateCompanyBranchRequest.BillToParentCompanyId;
        company.HeadOfficeCompId = updateCompanyBranchRequest.HeadOfficeCompId;
        company.RefCompanyId = updateCompanyBranchRequest.RefCompanyId;
        return company;
    }
}