using FluentValidation;
using Mapster;
using MediatR;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class CreateCaseCommandHandler : IRequestHandler<CreateCaseCommand, Guid>
{
    private readonly ICaseManagementRepository _repository;

    public CreateCaseCommandHandler(
                        ICaseManagementRepository repository)
    {
        _repository = repository; 
    }

    public async Task<Guid> Handle(CreateCaseCommand command, CancellationToken cancellationToken)
    {
        await new Validators.CreateCaseCommandValidator().ValidateAsync(command);

        /// 1.  validate inbound data model
        /// 2.  differentiate CRUD action being handled
        /// 3.  build appropriate entity & store to database
        //  create a job-card instance & store
        command.CreateCaseInputModel.CRMCase.CreatedBy = command.CreateCaseInputModel.ModifiedByUserId;
        command.CreateCaseInputModel.CRMCase.Created = command.CreateCaseInputModel.ModifiedDate;
        return await _repository.InsertAsync(
            command.CreateCaseInputModel.Adapt<CRMCase>());
    }
}

