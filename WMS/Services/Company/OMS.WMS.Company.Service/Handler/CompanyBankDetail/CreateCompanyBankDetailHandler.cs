using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.BankDetail;

namespace OMS.WMS.Company.Service.Handler.BankDetail;

public class CreateCompanyBankDetailHandler : IRequestHandler<CreateCompanyBankDetailCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    private readonly IContactService _contactService;
    public CreateCompanyBankDetailHandler(ICompanyService companyService, IContactService contactService)
    {
        _companyService = companyService;
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(CreateCompanyBankDetailCommand command, CancellationToken cancellationToken)
    {
        command.model.Id = Guid.NewGuid();
        var instance = await _companyService.GetCompanyBankDetails(command.model.CompanyId, command.model.BankId, command.model.BankAccountTypeId, command.model.BankBranchId);
        if (instance != null && instance.AccountNo == command.model.AccountNo)
            return OMSResponse.RecordExistsConflictResponse(instance.Adapt<CompanyBankDetail>(), "Company Bank Detail already exists!");

        instance = await _companyService.CreateCompanyBankDetail(command.model.Adapt<CompanyBankDetail>());
        if (instance != null)
            return OMSResponse.SuccessResponse(instance.Adapt<CompanyBankDetailDto>());

        return OMSResponse.CustomResponse(false);
    }
}