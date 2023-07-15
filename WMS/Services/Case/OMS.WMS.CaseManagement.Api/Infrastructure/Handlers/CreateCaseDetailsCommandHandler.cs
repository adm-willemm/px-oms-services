using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using Mapster;
using System;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class CreateCaseDetailsCommandHandler : IRequestHandler<CreateCaseDetailsCommand, CaseDetailsCreationOutputModel> 
{
    private readonly ICreateUpdateQuery _createUpdateQuery;

    public CreateCaseDetailsCommandHandler(ICreateUpdateQuery createUpdateQuery)
    {
        _createUpdateQuery = createUpdateQuery;
    }

    public async Task<CaseDetailsCreationOutputModel> Handle(CreateCaseDetailsCommand  command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateAsyncWithResult(CaseQueries.CreateCRMCaseDetails,
            new
            {
                command.CreateCaseInputModel.CompanyId,
                command.CreateCaseInputModel.CrmTeamId, 
                command.CreateCaseInputModel.StockItemId,
                command.CreateCaseInputModel.CrmUserId, 
                command.CreateCaseInputModel.Description,
                command.CreateCaseInputModel.ContactPersonId,
                command.CreateCaseInputModel.ContactPersonType, 
                command.CreateCaseInputModel.RequestTypeId,
                command.CreateCaseInputModel.ServiceTypeId, 
                command.CreateCaseInputModel.ServiceCaseItemId,
                command.CreateCaseInputModel.CaseCategoryId, 
                command.CreateCaseInputModel.FileReferenceToken,
                command.CreateCaseInputModel.ActionBy,
                command.CreateCaseInputModel.ActionDate,
            });

        var model = new CaseDetailsCreationOutputModel
        {
            CaseId = operation.Data?.ToString(),
            Response = operation.Adapt<SpResponse>(),
        };

        return model;
    }
}

