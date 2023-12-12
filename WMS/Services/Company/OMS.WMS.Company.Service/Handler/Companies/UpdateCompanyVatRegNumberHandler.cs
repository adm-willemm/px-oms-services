using Mapster;
using OMS.WMS.Company.Data.Validators.Company;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class UpdateCompanyVatRegNumberHandler : IRequestHandler<UpdateCompanyVatRegNumberCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public UpdateCompanyVatRegNumberHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyVatRegNumberCommand command, CancellationToken cancellationToken)
    {
        var resultModel = await _companyService.GetCompanyById(command.CompanyId);
        if (resultModel == null)
            return OMSResponse.CustomExistsResponse("Could not find a Company record to update!");


        resultModel.VatRegNumber = command.VatRegNumber;
        resultModel.Modified = DateTimeOffset.Now;
        resultModel.ModifiedBy = Guid.Empty;

        if (await _companyService.UpdateCompany(resultModel))
            return OMSResponse.SuccessResponse(resultModel);

        return OMSResponse.CustomResponse(false);
    }
}