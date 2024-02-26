using Mapster;
using OMS.WMS.Company.Service.Command.BankDetail;
using OMS.WMS.Company.Service.Command.Company;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.Company.Service.Handler.BankDetail;

public class UpdateCompanyBankDetailHandler : IRequestHandler<UpdateCompanyBankDetailCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    //private readonly IContactService _contactService;

    public UpdateCompanyBankDetailHandler(ICompanyService companyService)
    {
        _companyService = companyService;
        //_contactService = contactService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyBankDetailCommand command, CancellationToken cancellationToken)
    {
        var companyBankDetail = await _companyService.GetCompanyBankDetailById(command.model.Id);
        if (companyBankDetail == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Company Bank detail record to update!");

        command.model.Created = companyBankDetail.Created;
        command.model.CreatedBy = companyBankDetail.CreatedBy;
        command.model.Modified = DateTimeOffset.Now;

        if (await _companyService.UpdateCompanyBankDetail(command.model.Adapt<CompanyBankDetail>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}