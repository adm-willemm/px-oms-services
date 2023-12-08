using Mapster;
using OMS.WMS.Company.Service.Command.BankDetail;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.BankDetail;

public class UpdateCompanyBankDetailHandler : IRequestHandler<UpdateCompanyBankDetailCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    private readonly IContactService _contactService;

    public UpdateCompanyBankDetailHandler(ICompanyService companyService, IContactService contactService)
    {
        _companyService = companyService;
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyBankDetailCommand command, CancellationToken cancellationToken)
    {
        if (await _companyService.UpdateCompanyBankDetail(command.model.Adapt<CompanyBankDetail>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}