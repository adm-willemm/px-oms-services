using Mapster;
using MediatR;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class UpdateCaseCommandHandler : IRequestHandler<UpdateCaseCommand, bool>
{
    private readonly ICaseManagementRepository _repository;

    public UpdateCaseCommandHandler(
                        ICaseManagementRepository repository)
    {
        _repository = repository;  
    }

    public async Task<bool> Handle(UpdateCaseCommand command, CancellationToken cancellationToken)
    {
        await new Validators.UpdateCaseCommandValidator().ValidateAsync(command);

        /// 1.  validate inbound data model
        /// 2.  differentiate CRUD action being handled
        /// 3.  build appropriate entity & store to database
        //  create a job-card instance & store
        command.UpdateCaseInputModel.CRMCase.CreatedBy = command.UpdateCaseInputModel.ModifiedByUserId;
        command.UpdateCaseInputModel.CRMCase.Created = command.UpdateCaseInputModel.ModifiedDate;

        return await _repository.UpdateAsync(command.UpdateCaseInputModel.CRMCase.Adapt<CRMCase>());
    }
}
