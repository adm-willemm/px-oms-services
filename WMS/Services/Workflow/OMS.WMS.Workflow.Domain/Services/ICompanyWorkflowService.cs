
namespace OMS.WMS.Workflow.Domain.Services;

using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Entities = BuildingBlocks.Domain.Entities;

public interface ICompanyWorkflowService
{
    Task<List<Entities.CompanyWorkflowAction>> GetWorkflowActions();
    Task<List<Entities.CompanyWorkflowAction>> GetWorkflowActions(Guid cid);
    Task<ProcessWorkflowResponse> ProcessWorkflow(Models.Commands.ProcessCompanyWorkflowCommand cmd, CancellationToken token = default);

    Task<Entities.CompanyWorkflow> AddCompanyWorkflow(Entities.CompanyWorkflow model);
    Task<bool> UpdateCompanyWorkflow(Entities.CompanyWorkflow model);

    Task<Entities.CompanyWorkflow> GetCompanyWorkflowById(Guid cid);

    Task<PageData<CompanyWorkflow>> GetAllCompanyWorkFlows(PaginationModel pagination, GetCompanyWorkflowsFilter filter, CancellationToken token = default);

    Task<bool> ConvertSalesLeadToRetailer(Guid cid, CancellationToken token = default);
}
