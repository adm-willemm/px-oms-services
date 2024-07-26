using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UpdateBankAccountTypeHandler : IRequestHandler<UpdateBankAccountTypeCommand, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public UpdateBankAccountTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(UpdateBankAccountTypeCommand command, CancellationToken cancellationToken)
    {
        var BankAccountType = await _utilityService.GetBankAccountTypeById(command.model.Id);
        if (BankAccountType == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Bank Account Type record to update!");

        command.model.Created = BankAccountType.Created;
        command.model.CreatedBy = BankAccountType.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _utilityService.UpdateBankAccountType(command.model.Adapt<BankAccountType>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}