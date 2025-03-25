using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.BankBranch;
using OMS.WMS.Company.Service.Command.BusinessHours;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.BankBranch;

public class CreateBankBranchHandler : IRequestHandler<CreateBankBranchCommand, OMSResponse>
{
    private readonly IBankBranchService _bankBranchService;
    public CreateBankBranchHandler(IBankBranchService bankBranchService)
    {
        _bankBranchService = bankBranchService;
    }

    public async Task<OMSResponse> Handle(CreateBankBranchCommand command, CancellationToken cancellationToken)
    {
        var exist = await _bankBranchService.GetBankBranchByBankIdAndBranchCode(command.model.BankId, command.model.Code);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist, "Bank Branch with code: " + command.model.Code + " already exists!");

        command.model.IsActive = true;

        var instance = await _bankBranchService.CreateBankBranch(command.model.Adapt<BuildingBlocks.Domain.Entities.BankBranch>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}