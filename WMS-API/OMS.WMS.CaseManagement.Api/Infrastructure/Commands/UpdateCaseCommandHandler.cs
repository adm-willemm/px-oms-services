using Mapster;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class UpdateCaseCommandHandler : IUpdateCaseCommandHandler
{
    private readonly ICaseManagementRepository _repository;

    public UpdateCaseCommandHandler(
                        ICaseManagementRepository icmrepo)
    {
        _repository = icmrepo;
    }

    public async Task<bool> HandleAsync(CRUDCaseCommand command)
    {
        await new Validators.CRUDCaseCommandValidator().ValidateAsync(command);

        /// 1.  validate inbound data model
        /// 2.  differentiate CRUD action being handled
        /// 3.  build appropriate entity & store to database
        //  create a job-card instance & store
        command.CRMCase.CreatedBy = command.ModifiedByUserId;
        command.CRMCase.Created = command.ModifiedDate;

        return await _repository.UpdateAsync(command.CRMCase.Adapt<CRMCase>());
    }
}
