using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class DeleteCaseCommandHandler : IDeleteCaseCommandHandler
{
    private readonly ICaseManagementRepository _repository;

    public DeleteCaseCommandHandler(ICaseManagementRepository icmrepo)
    {
        _repository = icmrepo;
    }

    public async Task<bool> HandleAsync(CRUDCaseCommand command)
    {
        await new Validators.CRUDCaseCommandValidator().ValidateAsync(command);

        /// 1.  validate inbound data model
        /// 2.  differentiate CRUD action being handled
        /// 3.  build appropriate entity & store to database
        ////  NB! TODO, MUST VALIDATE CURRENT-STATUS BEFORE DELETION!
        return await _repository.DeleteAsync(command.CRMCase.Id);
    }
}
