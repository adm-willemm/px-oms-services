using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCaseByIdCommandHandler : IRequestHandler<GetCaseByIdCommand, CRMCase> 
{
    private readonly ICaseManagementRepository _repository;

    public GetCaseByIdCommandHandler(   
                        ICaseManagementRepository repository) 
    {
        _repository = repository;
    }

    public async Task<CRMCase?> Handle(GetCaseByIdCommand command, CancellationToken cancellationToken)
    {
        return await _repository.GetAsync(Guid.Parse(command.CaseId));
    }
}

