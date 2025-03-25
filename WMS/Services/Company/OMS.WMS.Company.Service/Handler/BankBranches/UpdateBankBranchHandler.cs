using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.BankBranch;
using OMS.WMS.Company.Service.Command.Contacts;

namespace OMS.WMS.Company.Service.Handler.BankBranch;

public class UpdateBankBranchHandler : IRequestHandler<UpdateBankBranchCommand, OMSResponse>
{
    private readonly IBankBranchService _bankBranchService;
    public UpdateBankBranchHandler(IBankBranchService bankBranchService)
    {
        _bankBranchService = bankBranchService;
    }

    public async Task<OMSResponse> Handle(UpdateBankBranchCommand command, CancellationToken cancellationToken)
    {
        var bankBranch = await _bankBranchService.GetBankBranchById(command.model.Id);
        if (bankBranch == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Bank Branch record to update!");

        command.model.Created = bankBranch.Created;
        command.model.CreatedBy = bankBranch.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _bankBranchService.UpdateBankBranch(command.model.Adapt<BuildingBlocks.Domain.Entities.BankBranch>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}