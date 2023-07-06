using MediatR;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class DeleteCaseCommandHandler : IRequestHandler<DeleteCaseCommand, bool>
{
    private readonly ICaseManagementRepository _repository;

    public DeleteCaseCommandHandler(ICaseManagementRepository repository)
    {
        _repository = repository; 
    }

    public async Task<bool> Handle(DeleteCaseCommand command, CancellationToken cancellationToken)
    {
        //await new Validators.CRUDCaseCommandValidator().ValidateAsync(command);

        /// 1.  validate inbound data model
        /// 2.  differentiate CRUD action being handled
        /// 3.  build appropriate entity & store to database
        ////  NB! TODO, MUST VALIDATE CURRENT-STATUS BEFORE DELETION!
        return await _repository.DeleteAsync(command.DeleteCaseInputModel.Id);
    }
}
