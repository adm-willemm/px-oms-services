using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCasesFilterCommandHandler : IRequestHandler<GetCasesFilterCommand, PagedList<CRMCase>>
{
    private readonly ICaseManagementRepository _repository;

    public GetCasesFilterCommandHandler(  
                        ICaseManagementRepository icmrepo)
    {
        _repository = icmrepo;
    }

    public async Task<PagedList<CRMCase>> Handle(GetCasesFilterCommand command, CancellationToken cancellationToken)
    {
        return await _repository.GetCRMCaseByFiltersAsync(command.CaseFilterRequest);
    }
}

